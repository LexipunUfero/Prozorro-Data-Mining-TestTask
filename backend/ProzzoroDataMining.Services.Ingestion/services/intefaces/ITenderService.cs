using ProzzoroDataMining.Services.Ingestion.models.DAO;

namespace ProzzoroDataMining.Services.Ingestion.services.intefaces;

public interface ITenderService
{
    Task<ConcurrencyLimiterSpeed?> Add(string id);
}