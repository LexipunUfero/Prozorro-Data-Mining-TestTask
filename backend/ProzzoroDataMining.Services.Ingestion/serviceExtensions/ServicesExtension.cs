using ProzzoroDataMining.Services.Ingestion.models.definitions;
using ProzzoroDataMining.Services.Ingestion.others;
using ProzzoroDataMining.Services.Ingestion.others.intefaces;
using ProzzoroDataMining.Services.Ingestion.repositories;
using ProzzoroDataMining.Services.Ingestion.repositories.dabberContext.context;
using ProzzoroDataMining.Services.Ingestion.repositories.interfaces;
using ProzzoroDataMining.Services.Ingestion.services;
using ProzzoroDataMining.Services.Ingestion.services.intefaces;

namespace ProzzoroDataMining.serviceExtension;

public static class ServicesExtension
{
    public static IServiceCollection AddServices(
        this IServiceCollection services)
    {
        #region services

        services.AddScoped<IDataIngestionService, DataIngestionService>();
        services.AddTransient<ITenderService, TenderService>();

        #endregion

        #region repositories

        services.AddScoped<IContractRepository, ContractRepository>();
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<IImportHistoryRepository, ImportHistoryRepository>();
        services.AddScoped<IProcurementItemRepository, ProcurementItemRepository>();
        services.AddScoped<ISupplierRepository, SupplierRepository>();
        services.AddScoped<ITenderRepository, TenderRepository>();
        services.AddScoped<IAnalyticRepository, AnalyticRepository>();

        #endregion

        #region other

        services.AddScoped<IConcurrencyLimiter, ConcurrencyLimiter>();
        services.AddScoped<ImportStatusCache>();
        services.AddScoped<ITenderRequests, TenderDataRequests>();
        services.AddSingleton<RequestTemplatesData>();
        services.AddSingleton<IProzzoroConnectionFactory, ProzzoroConnectionFactory>();
        #endregion

        return services;
    }
}