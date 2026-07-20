using ProzzoroDataMining.Data.models.dto;
using ProzzoroDataMining.Data.models.response;
using ProzzoroDataMining.Data.rabbitMQ.interfaces;
using ProzzoroDataMining.Data.services.interfaces;
using ProzzoroDataMining.Domain.repositories.interfaces;

namespace ProzzoroDataMining.Data.services;

public class AnaliticService : IAnaliticService
{
    private readonly IAnaliticRepository repository;
    private readonly IEventPublisher publisher;
    
    public AnaliticService(IAnaliticRepository repository,
        IEventPublisher publisher)
    {
        this.repository = repository;
    }

    public async Task<Result<List<ContractSumDTO>>> GetTopCustomers(int count)
    {
        try
        {
            var models = await repository.GetTopCustomers(count);

            return Result<List<ContractSumDTO>>.Success(
                models.Select(el => new ContractSumDTO()
                {
                    Amount = el.Sum,
                    Id = el.Id,
                    Name = el.Name,
                }).ToList()
            );
        }
        catch (Exception e)
        {
            return Result<List<ContractSumDTO>>.Fail(e.Message);
        }
    }

    public async Task<Result<List<ContractSumDTO>>> GetTopSuppliers(int count)
    {
        try
        {
            var models = await repository.GetTopSuppliers(count);

            return Result<List<ContractSumDTO>>.Success(models.Select(el => new ContractSumDTO()
            {
                Amount = el.Sum,
                Id = el.Id,
                Name = el.Name,
            }).ToList());
        }
        catch (Exception e)
        {
            return Result<List<ContractSumDTO>>.Fail(e.Message);
        }
    }

    public async Task<Result<object>> CallUpdate()
    {
        publisher.PublishAsync<object>("tender-loader-load", default);
        return Result<object>.Success(default);
    }

    public async Task<Result<TendersEconomyDTO>> GetTotalSavedMoney()
    {
        try
        {
            var savedMoney = await repository.GetTotalEconomy();
            return Result<TendersEconomyDTO>.Success(new TendersEconomyDTO { Amount = savedMoney });
        }
        catch (Exception e)
        {
            return Result<TendersEconomyDTO>.Fail(e.Message);
        }
    }
}