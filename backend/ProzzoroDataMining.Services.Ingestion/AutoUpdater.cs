using Microsoft.Extensions.Options;
using ProzzoroDataMining.Services.Ingestion.models.definitions;
using ProzzoroDataMining.Services.Ingestion.services.intefaces;

namespace ProzzoroDataMining.Services.Ingestion;

public class AutoUpdater : BackgroundService
{
    private readonly ILogger<AutoUpdater> _logger;
    private readonly IServiceProvider serviceProvider;
    private readonly RefreshScheduleData refreshSchedule;
    public AutoUpdater(ILogger<AutoUpdater> logger,
        IServiceProvider serviceProvider,
        IOptions<RefreshScheduleData>  refreshScheduleOptions)
    {
        _logger = logger;
        this.serviceProvider = serviceProvider;
        this.refreshSchedule = refreshScheduleOptions.Value;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var extraDays = 0;
        if (refreshSchedule.Time.Hours < DateTime.UtcNow.Hour ||
            (refreshSchedule.Time.Hours == DateTime.UtcNow.Hour &&
             refreshSchedule.Time.Minutes < DateTime.UtcNow.Minute))
        {
            extraDays = 1;
        }
        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(
                new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, DateTime.UtcNow.Day + extraDays,
                    refreshSchedule.Time.Hours, refreshSchedule.Time.Minutes, 0) - DateTime.UtcNow, stoppingToken);
            
            using var scope = serviceProvider.CreateScope();
            var handler = scope.ServiceProvider.GetRequiredService<IDataIngestionService>();
            await handler.LoadData();
            extraDays =  refreshSchedule.IntervalDays;
        }
    }
}