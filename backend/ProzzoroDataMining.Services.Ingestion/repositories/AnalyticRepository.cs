using Dapper;
using Npgsql;
using ProzzoroDataMining.Services.Ingestion.models.definitions;
using ProzzoroDataMining.Services.Ingestion.repositories.interfaces;

namespace ProzzoroDataMining.Services.Ingestion.repositories;

public class AnalyticRepository: IAnalyticRepository
{
    private readonly NpgsqlDataSource factory;
    private readonly RequestTemplatesData requestTemplates;
    
    public AnalyticRepository(NpgsqlDataSource factory, RequestTemplatesData requestTemplates)
    {
        this.factory = factory;
        this.requestTemplates = requestTemplates;
    }

    public async Task RefreshMaterializedTables()
    {
        await using var connection = factory.CreateConnection();
        await connection.QueryAsync(requestTemplates.AnaliticMaterializedTables_Refersh);
    }
}