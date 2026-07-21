using System.Data;
using Dapper;
using Npgsql;
using ProzzoroDataMining.Services.Ingestion.models.definitions;
using ProzzoroDataMining.Services.Ingestion.repositories.dabberContext.context;
using ProzzoroDataMining.Services.Ingestion.repositories.dabberContext.entities;
using ProzzoroDataMining.Services.Ingestion.repositories.interfaces;

namespace ProzzoroDataMining.Services.Ingestion.repositories;

public class ImportHistoryRepository: IImportHistoryRepository
{
    private readonly NpgsqlDataSource factory;
    private readonly RequestTemplatesData requestTemplates;
    public ImportHistoryRepository(NpgsqlDataSource factory, RequestTemplatesData requestTemplates)
    {
        this.factory = factory;
        this.requestTemplates = requestTemplates;
    }

    public async Task AddImport(DateTime date)
    {      
        var entity = new ImportHistoryEntity()
        {
            Date = date,
            Status = ImportStatus.inProgress,
        };
        
        await using var connection = factory.CreateConnection();
        await connection.ExecuteAsync(requestTemplates.ImportHistory_Insert,entity);
    }
    
    public async Task UpdateImport(ImportStatus status)
    {
        var entity = await GetLastImport();
        if (entity == null)
        {
            return;
        }
        entity.Status = status;
        
        await using var connection = factory.CreateConnection();
        await connection.ExecuteAsync(requestTemplates.ImportHistory_Update,entity);
    }

    public async Task<ImportHistoryEntity?> GetLastImport()
    {
        await using var connection = factory.CreateConnection();
        var entity = await connection.QueryFirstOrDefaultAsync<ImportHistoryEntity>(requestTemplates.ImportHistory_Get);
        return entity;
    }
}