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
       var result =  await context.TopCustomers
           .OrderByDescending(x => x.Sum)
           .Take(count)
           .Select(el=>new ContractsSumDAO()
           {
               Id = el.Id,
               Name = el.Name,
               Sum = el.Sum,
               Currency = "UAH"
           })
           .ToListAsync();
       return result;
    }
    
    public async Task<List<ContractsSumDAO>> GetTopSuppliers(int count)
    {

       var result =await context.TopSuppliers
           .OrderByDescending(x => x.Sum)
           .Take(count)
           .Select(el=>new ContractsSumDAO()
           {
               Id = el.Id,
               Name = el.Name,
               Sum = el.Sum,
               Currency = "UAH"
           })
           .ToListAsync();

       
        return result;
    }

    public async Task<float> GetTotalEconomy()
    {
        var result = await context.TotalEconomy.FirstAsync();

        return result.TotalSum;
    } 
    
}