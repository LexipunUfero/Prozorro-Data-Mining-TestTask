using Microsoft.EntityFrameworkCore;
using ProzzoroDataMining.Domain.context;

namespace ProzzoroDataMining.serviceExtension;

public static class DbInfrastructureExtension
{
    public static IServiceCollection AddDbInfrastructure(
        this IServiceCollection services,
        IConfiguration config)
    {
        var connectionString = config.GetConnectionString("DefaultConnection");
       
        services.AddDbContext<ProzzoroDbContext>(opt =>
        {
            opt.UseNpgsql(connectionString);
            opt.LogTo(Console.WriteLine, LogLevel.Information);
        });
        
        return services;
    }
}