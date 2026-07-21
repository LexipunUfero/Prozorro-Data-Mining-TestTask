using System.Data;
using Dapper;
using Npgsql;
using ProzzoroDataMining.Services.Ingestion.models.DAO;
using ProzzoroDataMining.Services.Ingestion.models.definitions;
using ProzzoroDataMining.Services.Ingestion.models.entities;
using ProzzoroDataMining.Services.Ingestion.repositories.interfaces;

namespace ProzzoroDataMining.Services.Ingestion.repositories;

public class ContractRepository: IContractRepository
{
    private readonly NpgsqlDataSource factory;
    private readonly RequestTemplatesData requestTemplates;

    public ContractRepository(NpgsqlDataSource factory, RequestTemplatesData requestTemplates)
    {
        this.factory =factory;
        this.requestTemplates = requestTemplates;
    }

    public async Task<int> Add(int tenderId,BudgetDAO model)
    {
        
        var entity = new ContractEntity
        {
            TenderId = tenderId,
            Amount = model.Amount,
            Currency = model.Currency,
        };
        
        await using var connection = factory.CreateConnection(); 
        return await connection.ExecuteScalarAsync<int>(requestTemplates.Contract_Insert, entity);
    }
}