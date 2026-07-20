using ProzzoroDataMining.Data.rabbitMQ;
using ProzzoroDataMining.Data.rabbitMQ.interfaces;
using ProzzoroDataMining.Data.services;
using ProzzoroDataMining.Data.services.interfaces;
using ProzzoroDataMining.Domain.repositories;
using ProzzoroDataMining.Domain.repositories.interfaces;
using RabbitMQ.Client;

namespace ProzzoroDataMining.serviceExtension;

public static class ServicesExtension
{
    public static IServiceCollection AddServices(
        this IServiceCollection services)
    {
        #region services

        services.AddScoped<IAnaliticService, AnaliticService>();

        #endregion

        #region repositories

        services.AddScoped<IAnaliticRepository, AnaliticRepository>();

        #endregion

        #region other

        services.AddSingleton<IEventPublisher, RabbitMQPublisher>();
        

        #endregion
        
        return services;
    }
}