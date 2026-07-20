using System.Data;
using Npgsql;

namespace ProzzoroDataMining.serviceExtension;

public static class DbInfrastructureExtension
{
    public static IServiceCollection AddDbInfrastructure(
        this IServiceCollection services,
        IConfiguration config)
    {
        var connectionString = config.GetConnectionString("DefaultConnection");
       
        services.AddSingleton<NpgsqlDataSource>(sp =>
        {
            return NpgsqlDataSource.Create(connectionString);
        });
        
        services.AddTransient<IDbConnection>(sp =>
            sp.GetRequiredService<NpgsqlDataSource>().CreateConnection());
        
        return services;
    }
}