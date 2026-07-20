using ProzzoroDataMining.Services.Ingestion.services.intefaces;

namespace ProzzoroDataMining.Services.Ingestion;

public class AutoUpdater : BackgroundService
{
    private readonly ILogger<AutoUpdater> _logger;
    private readonly IServiceProvider serviceProvider;
    
    public AutoUpdater(ILogger<AutoUpdater> logger,
        IServiceProvider serviceProvider)
    {
        _logger = logger;
        this.serviceProvider = serviceProvider;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using var scope = serviceProvider.CreateScope();
            var handler = scope.ServiceProvider.GetRequiredService<IDataIngestionService>();
            await handler.LoadData();

            await Task.Delay(new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, DateTime.UtcNow.Day + 1, 0,0,0) - DateTime.UtcNow, stoppingToken);
        }
    }
}