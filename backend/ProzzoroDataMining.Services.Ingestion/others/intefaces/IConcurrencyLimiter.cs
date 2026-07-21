using ProzzoroDataMining.Services.Ingestion.models.DAO;

namespace ProzzoroDataMining.Services.Ingestion.others.intefaces;

public interface IConcurrencyLimiter
{
    Task ExecuteAsync(Func<Task<ConcurrencyLimiterSpeed?>> func);
    Task<T> ExecuteAsync<T>(Func<Task<T>> func);
}