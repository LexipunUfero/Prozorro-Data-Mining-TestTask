namespace ProzzoroDataMining.Services.Ingestion.repositories.interfaces;

public interface ICustomerRepository
{
    Task<int> Add(string name);
    Task<int> GetId(string name);
}