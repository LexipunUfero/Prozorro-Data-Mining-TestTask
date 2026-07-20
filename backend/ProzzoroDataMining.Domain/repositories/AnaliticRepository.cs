using Microsoft.EntityFrameworkCore;
using ProzzoroDataMining.Data.models.dao;
using ProzzoroDataMining.Domain.context;
using ProzzoroDataMining.Domain.repositories.interfaces;

namespace ProzzoroDataMining.Domain.repositories;

public class AnaliticRepository: IAnaliticRepository
{
    private readonly ProzzoroDbContext context;
    public AnaliticRepository(ProzzoroDbContext context)
    {
        this.context = context;
    }

    public async Task<List<ContractsSumDAO>> GetTopCustomers(int count)
    {
       var result =  await context.Contracts
            .Where(el=>el.Currency == "UAH")
            .GroupBy(el => el.Tender.CustomerId)
            .Select(el => new
            {
                Id = el.Key,
                TotalSum = el.Sum(x => x.Amount)
            })
            .OrderByDescending(el => el.TotalSum)
            .Take(count)
            .Join(context.Customers,
                el => el.Id,
                el => el.Id,
                (el, customer) => new ContractsSumDAO()
                {
                    Id = customer.Id,
                    Name = customer.Name,
                    Sum = el.TotalSum,
                    Currency = "UAH"
                }).ToListAsync();
       return result;
    }
    
    public async Task<List<ContractsSumDAO>> GetTopSuppliers(int count)
    {

       var result =await context.Suppliers
            .Select(el => new ContractsSumDAO
            {
               Id = el.Id,
               Name = el.Name,
               Sum = el.Tenders
                    .SelectMany(tender => tender.Contracts)
                    .Where(contract => contract.Currency == "UAH")
                    .Sum(contract => contract.Amount),
               Currency = "UAH"
                
            })
            .OrderByDescending(el => el.Sum)
            .Take(count)
            .ToListAsync();

       
        return result;
    }

    public async Task<float> GetTotalEconomy()
    {
        var result = await context.Tenders
            .Where(el=>el.BudgetCurrency == "UAH")
            .Select(el=>new
            {
                Budget = el.Budget,
                ContractSum = el.Contracts
                    .Where(contract => contract.Currency == "UAH")
                    .Sum(contract => contract.Amount),
            })
            .SumAsync(el=>el.Budget -  el.ContractSum);

        return result;
    } 
    
}