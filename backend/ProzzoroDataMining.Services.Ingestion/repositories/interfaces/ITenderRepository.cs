using ProzzoroDataMining.Services.Ingestion.models.DAO;

namespace ProzzoroDataMining.Services.Ingestion.repositories.interfaces;

public interface ITenderRepository
{
    Task<int> Add(TenderDAO tender);
}