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
    private readonly IDbConnection connection;
    private readonly RequestTemplatesData requestTemplates;
    public ImportHistoryRepository(IDbConnection connection, RequestTemplatesData requestTemplates)
    {
        this.connection = connection;
        this.requestTemplates = requestTemplates;
    }

    public async Task AddImport(DateTime date)
    {
        if (connection.State != System.Data.ConnectionState.Open)
            await ((NpgsqlConnection)connection).OpenAsync();
        
        var entity = new ImportHistoryEntity()
        {
            Date = date,
            Status = ImportStatus.inProgress,
        };

        await connection.ExecuteAsync(requestTemplates.ImportHistory_Insert,entity);
    }
    
    public async Task UpdateImport(ImportStatus status)
    {
        if (connection.State != System.Data.ConnectionState.Open)
            await ((NpgsqlConnection)connection).OpenAsync();
        
        var entity = await GetLastImport();
        if (entity == null)
        {
            return;
        }
        entity.Status = status;
        
        await connection.ExecuteAsync(requestTemplates.ImportHistory_Update,entity);
    }

    public async Task<ImportHistoryEntity?> GetLastImport()
    {
        if (connection.State != System.Data.ConnectionState.Open)
            await ((NpgsqlConnection)connection).OpenAsync();
        
        var entity = await connection.QueryFirstOrDefaultAsync<ImportHistoryEntity>(requestTemplates.ImportHistory_Get);
        return entity;
    }
}