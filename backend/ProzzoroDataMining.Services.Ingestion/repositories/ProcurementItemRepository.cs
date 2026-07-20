using System.Data;
using Dapper;
using Npgsql;
using ProzzoroDataMining.Services.Ingestion.models.DAO;
using ProzzoroDataMining.Services.Ingestion.models.definitions;
using ProzzoroDataMining.Services.Ingestion.repositories.dabberContext.context;
using ProzzoroDataMining.Services.Ingestion.repositories.interfaces;

namespace ProzzoroDataMining.Services.Ingestion.repositories;

public class ProcurementItemRepository: IProcurementItemRepository
{
    private readonly NpgsqlDataSource factory;
    private readonly RequestTemplatesData requestTemplates;
    public ProcurementItemRepository( NpgsqlDataSource factory, RequestTemplatesData requestTemplates)
    {
        this.factory = factory;
        this.requestTemplates = requestTemplates;
    }
    
    public async Task<int> Add(ProcurementItemDAO model)
    {
       using var connection = factory.CreateConnection();
       await connection.OpenAsync();
        try
        {
            return await connection.ExecuteScalarAsync<int>(requestTemplates.ProcurementItem_Insert, model);
        }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            return await GetId(model);
        }
    }

    public async Task<int> GetId(ProcurementItemDAO model)
    {
        using var connection = factory.CreateConnection();
        await connection.OpenAsync();
        
        return await connection.QueryFirstAsync<int>(requestTemplates.ProcurementItem_GetId, model);
    }
}