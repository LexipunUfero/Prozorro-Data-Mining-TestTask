using System.Diagnostics;
using System.Net;
using Microsoft.Extensions.Options;
using ProzzoroDataMining.Services.Ingestion.models.DAO;
using ProzzoroDataMining.Services.Ingestion.models.definitions;
using ProzzoroDataMining.Services.Ingestion.others.intefaces;

namespace ProzzoroDataMining.Services.Ingestion.others;

public class ConcurrencyLimiter : IConcurrencyLimiter
{
    private readonly SemaphoreSlim semaphore;
    private readonly object _lock = new object();
    private readonly ConcurrencyLimiterData limiterData;
    private bool? wasIncreased;
    private int currentStep;
    private int currentLimit;
    private DateTime lastUpdate;
    private float lastProcessSpeed;
    private ILogger<ConcurrencyLimiter> logger;

    public ConcurrencyLimiter(IOptions<ConcurrencyLimiterData> options,
        ILogger<ConcurrencyLimiter> logger)
    {
        limiterData = options.Value;
        this.logger = logger;

        if (!limiterData.MaxThreads.HasValue)
        {
            limiterData.MaxThreads = Environment.ProcessorCount;
            if (limiterData.MaxThreads < 1)
            {
                limiterData.MaxThreads = 1;
            }
        }

        if (!limiterData.InitialThreads.HasValue)
        {
            limiterData.InitialThreads = limiterData.MaxThreads - Process.GetCurrentProcess().Threads.Count;
            if (limiterData.InitialThreads < 1)
            {
                limiterData.InitialThreads = 1;
            }
        }

        if (!limiterData.ThreadStep.HasValue)
        {
            limiterData.ThreadStep = limiterData.InitialThreads / 2;
            if (limiterData.ThreadStep < 1)
            {
                limiterData.ThreadStep = 1;
            }
        }

        currentLimit = limiterData.MaxThreads.Value;
        currentStep = limiterData.ThreadStep.Value;
        semaphore = new SemaphoreSlim(limiterData.InitialThreads.Value, limiterData.MaxThreads.Value);
    }

    private void IncreaseLimit(ConcurrencyLimiterSpeed speed)
    {
        if (!speed.ProcessSpeed.HasValue)
        {
            return;
        }
        
        if (DateTime.Now - lastUpdate < TimeSpan.FromSeconds(limiterData.ThreadStepCouldown))
        {
            return;
        }

        if (lastProcessSpeed > 0
            && speed.ProcessSpeed < speed.LoadSpeed
            && speed.ProcessSpeed - lastProcessSpeed > lastProcessSpeed * 0.1)
        {
            lock (_lock)
            {
                lastProcessSpeed = speed.ProcessSpeed.Value;
            }

            DecreaseLimit();
        }

        if (speed.LoadSpeed > speed.ProcessSpeed)
        {
            lock (_lock)
            {
                if (wasIncreased == null || wasIncreased.Value)
                {
                    currentStep = limiterData.ThreadStep.Value;
                }
                else
                {
                    currentStep = (int)(limiterData.ThreadStep.Value / limiterData.StepCalibration);
                }

                int step = (limiterData.MaxThreads.Value - currentLimit) > currentStep
                    ? currentStep
                    : limiterData.MaxThreads.Value - currentLimit;

                for (int i = 0; i < step; i++)
                {
                    semaphore.Release();
                }

                currentLimit += step;
                wasIncreased = true;
                lastUpdate = DateTime.Now;
                lastProcessSpeed = speed.ProcessSpeed.Value;
            }
        }
    }

    private void DecreaseLimit()
    {
        lock (_lock)
        {
            if (DateTime.Now - lastUpdate < TimeSpan.FromSeconds(limiterData.ThreadStepCouldown))
            {
                return;
            }

            if (wasIncreased == null || !wasIncreased.Value)
            {
                currentStep = limiterData.ThreadStep.Value;
            }
            else
            {
                currentStep = (int)(limiterData.ThreadStep.Value / limiterData.StepCalibration);
            }

            int step = currentLimit > currentStep
                ? currentStep
                : currentStep - 1;

            for (int i = 0; i < step; i++)
            {
                semaphore.Wait(0);
            }

            currentLimit += step;
            wasIncreased = false;
            lastUpdate = DateTime.Now;
        }
    }

    private async Task<bool> RunnerAsync(Func<Task<ConcurrencyLimiterSpeed?>> func)
    {
        await semaphore.WaitAsync();
        ConcurrencyLimiterSpeed? result = null;

        try
        {
            result = await func();
        }
        catch (HttpRequestException exception)
        {
            logger.LogInformation("Handled HttpRequestException: {Message}", exception.Message);
            if (exception.StatusCode == HttpStatusCode.TooManyRequests || (int)exception.StatusCode >= 500)
            {
                return false;
            }
        }
        finally
        {
            semaphore.Release();
        }
        
        logger.LogInformation("Process speed: Loading ({LoadSpeed}ms) and saving to database ({ProcessSPeed}ms)", result.LoadSpeed, result.ProcessSpeed);

        if (result != null)
        {
            IncreaseLimit(result);
        }

        return true;
    }

    public async Task ExecuteAsync(Func<Task<ConcurrencyLimiterSpeed?>> func)
    {
        while (!(await RunnerAsync(func)))
        {
        }
    }
    
    public async Task<T> ExecuteAsync<T>(Func<Task<T>> func)
    {
        T result = default;
        
        while (!(await RunnerAsync(async () =>
               {
                   var time =  DateTime.Now;
                   result = await func();
                   var speed = new ConcurrencyLimiterSpeed()
                   {
                       LoadSpeed = (DateTime.Now - time).Milliseconds,
                   };
                   
                   return speed;
               })))
        {
        }

        return result;
    }
}