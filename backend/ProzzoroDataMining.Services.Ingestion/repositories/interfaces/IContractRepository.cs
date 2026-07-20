using ProzzoroDataMining.Services.Ingestion.models.DAO;

namespace ProzzoroDataMining.Services.Ingestion.repositories.interfaces;

public interface IContractRepository
{
    Task<int> Add(int tenderId, BudgetDAO model);
}