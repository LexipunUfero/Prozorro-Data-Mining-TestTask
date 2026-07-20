using ProzzoroDataMining.Services.Ingestion.repositories.dabberContext.entities;

namespace ProzzoroDataMining.Services.Ingestion.repositories.interfaces;

public interface IImportHistoryRepository
{
    Task AddImport(DateTime date);
    Task UpdateImport(ImportStatus status);
    Task<ImportHistoryEntity?> GetLastImport();
}