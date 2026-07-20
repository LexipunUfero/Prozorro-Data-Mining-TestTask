using System.Data;
using Dapper;
using Npgsql;
using ProzzoroDataMining.Services.Ingestion.models.definitions;
using ProzzoroDataMining.Services.Ingestion.models.entities;
using ProzzoroDataMining.Services.Ingestion.repositories.dabberContext.context;
using ProzzoroDataMining.Services.Ingestion.repositories.interfaces;

namespace ProzzoroDataMining.Services.Ingestion.repositories;

public class CustomerRepository: ICustomerRepository
{
    private readonly IDbConnection connection;
    private readonly RequestTemplatesData requestTemplates;

    public CustomerRepository(IDbConnection connection, RequestTemplatesData requestTemplates)
    {
        this.connection = connection;
        this.requestTemplates = requestTemplates;
    }

    public async Task<int> Add(string name)
    {
        if (connection.State != System.Data.ConnectionState.Open)
            await ((NpgsqlConnection)connection).OpenAsync();
        
        try
        {
            var entity = new CustomerEntity { Name = name };
            return await connection.ExecuteScalarAsync<int>(requestTemplates.Customer_Insert, entity);
        }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            return await GetId(name);
        }
    }

    public async Task<int> GetId(string name)
    {
        if (connection.State != System.Data.ConnectionState.Open)
            await ((NpgsqlConnection)connection).OpenAsync();
        
        var entity = new CustomerEntity { Name = name };
        return await connection.QueryFirstAsync<int>(requestTemplates.Customer_GetId, entity);
    }
}