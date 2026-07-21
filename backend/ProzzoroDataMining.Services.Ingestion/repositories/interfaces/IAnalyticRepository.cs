namespace ProzzoroDataMining.Services.Ingestion.repositories.interfaces;

public interface IAnalyticRepository
{
    Task RefreshMaterializedTables();
}