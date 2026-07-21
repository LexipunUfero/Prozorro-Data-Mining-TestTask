using System.Data;
using Dapper;
using Npgsql;
using ProzzoroDataMining.Services.Ingestion.models.definitions;
using ProzzoroDataMining.Services.Ingestion.models.entities;
using ProzzoroDataMining.Services.Ingestion.repositories.dabberContext.context;
using ProzzoroDataMining.Services.Ingestion.repositories.interfaces;

namespace ProzzoroDataMining.Services.Ingestion.repositories;

public class CustomerRepository : ICustomerRepository
{
    private readonly NpgsqlDataSource factory;
    private readonly RequestTemplatesData requestTemplates;

    public CustomerRepository(NpgsqlDataSource factory, RequestTemplatesData requestTemplates)
    {
        this.factory = factory;
        this.requestTemplates = requestTemplates;
    }

    public async Task<int> Add(string name)
    {
        try
        {
            var entity = new CustomerEntity { Name = name };
            await using var connection = factory.CreateConnection();
            return await connection.ExecuteScalarAsync<int>(requestTemplates.Customer_Insert, entity);
        }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            return await GetId(name);
        }
    }

    public async Task<int> GetId(string name)
    {
        var entity = new CustomerEntity { Name = name };
        await using var connection = factory.CreateConnection();
        return await connection.QueryFirstAsync<int>(requestTemplates.Customer_GetId, entity);
    }
}