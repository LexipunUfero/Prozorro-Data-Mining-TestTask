using ProzzoroDataMining.Services.Ingestion.models.DAO;

namespace ProzzoroDataMining.Services.Ingestion.repositories.interfaces;

public interface IProcurementItemRepository
{
    Task<int> Add(ProcurementItemDAO model);
    Task<int> GetId(ProcurementItemDAO model);
}