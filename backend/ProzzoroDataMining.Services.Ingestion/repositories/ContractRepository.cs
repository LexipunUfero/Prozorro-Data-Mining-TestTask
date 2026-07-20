using System.Data;
using Dapper;
using Npgsql;
using ProzzoroDataMining.Services.Ingestion.models.DAO;
using ProzzoroDataMining.Services.Ingestion.models.definitions;
using ProzzoroDataMining.Services.Ingestion.models.entities;
using ProzzoroDataMining.Services.Ingestion.repositories.dabberContext.context;
using ProzzoroDataMining.Services.Ingestion.repositories.interfaces;

namespace ProzzoroDataMining.Services.Ingestion.repositories;

public class ContractRepository: IContractRepository
{
    private readonly IDbConnection connection;
    private readonly RequestTemplatesData requestTemplates;

    public ContractRepository(IDbConnection connection, RequestTemplatesData requestTemplates)
    {
        this.connection =connection;
        this.requestTemplates = requestTemplates;
    }

    public async Task<int> Add(int tenderId,BudgetDAO model)
    {
        if (connection.State != System.Data.ConnectionState.Open)
            await ((NpgsqlConnection)connection).OpenAsync();
        
        var entity = new ContractEntity
        {
            TenderId = tenderId,
            Amount = model.Amount,
            Currency = model.Currency,
        };
        
        return await connection.ExecuteScalarAsync<int>(requestTemplates.Contract_Insert, entity);
    }
}