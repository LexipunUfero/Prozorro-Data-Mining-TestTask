using ProzzoroDataMining.Services.Ingestion.models.definitions;

namespace ProzzoroDataMining.serviceExtension;

public static class ConfigsExtension
{
    public static IServiceCollection AddConfigs(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<CacheKeysData>(configuration.GetSection("CacheKeysData"));
        services.Configure<ConcurrencyLimiterData>(configuration.GetSection("ConcurrencyLimiterData"));
        services.Configure<TendersFilterData>(configuration.GetSection("TenderFilterData"));
        services.Configure<TenderSourceData>(configuration.GetSection("TenderSourceData"));
        services.Configure<RefreshScheduleData>(configuration.GetSection("RefreshScheduleData"));
        
        return services;
    }
}