using ProzzoroDataMining.Data.models.dto;
using ProzzoroDataMining.Data.models.response;

namespace ProzzoroDataMining.Data.services.interfaces;

public interface IAnaliticService
{
    Task<Result<List<ContractSumDTO>>> GetTopCustomers(int count);
    Task<Result<List<ContractSumDTO>>> GetTopSuppliers(int count);
    Task<Result<TendersEconomyDTO>> GetTotalSavedMoney();
    Task<Result<bool>> CallUpdate();
}