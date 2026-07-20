namespace ProzzoroDataMining.Services.Ingestion.repositories.interfaces;

public interface ISupplierRepository
{
    Task<int> Add(string name);
    Task<int> GetId(string name);
}