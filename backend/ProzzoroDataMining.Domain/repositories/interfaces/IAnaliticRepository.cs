using ProzzoroDataMining.Data.models.dao;

namespace ProzzoroDataMining.Domain.repositories.interfaces;

public interface IAnaliticRepository
{
    Task<List<ContractsSumDAO>> GetTopCustomers(int count);
    Task<List<ContractsSumDAO>> GetTopSuppliers(int count);
    Task<float> GetTotalEconomy();
}