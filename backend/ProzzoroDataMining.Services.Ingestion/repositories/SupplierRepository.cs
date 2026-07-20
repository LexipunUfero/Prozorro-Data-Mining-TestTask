using System.Data;
using Dapper;
using Npgsql;
using ProzzoroDataMining.Services.Ingestion.models.definitions;
using ProzzoroDataMining.Services.Ingestion.models.entities;
using ProzzoroDataMining.Services.Ingestion.repositories.dabberContext.context;
using ProzzoroDataMining.Services.Ingestion.repositories.interfaces;

namespace ProzzoroDataMining.Services.Ingestion.repositories;

public class SupplierRepository: ISupplierRepository
{
    private readonly NpgsqlDataSource factory;
    private readonly RequestTemplatesData requestTemplates;

    public SupplierRepository(NpgsqlDataSource factory, RequestTemplatesData requestTemplates)
    {
        this.factory = factory;
        this.requestTemplates = requestTemplates;
    }

    public async Task<int> Add(string name)
    {
        using var connection = factory.CreateConnection();
        await connection.OpenAsync();
        try
        {
            var entity = new SupplierEntity() { Name = name };
            return await connection.ExecuteScalarAsync<int>(requestTemplates.Supplier_Insert, entity);
        }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            return await GetId(name);
        }
    }

    public async Task<int> GetId(string name)
    {
        using var connection = factory.CreateConnection();
        await connection.OpenAsync();
        
        var entity = new SupplierEntity() { Name = name };
        return await connection.QueryFirstAsync<int>(requestTemplates.Supplier_GetId, entity);
    }
}