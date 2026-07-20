namespace ProzzoroDataMining.Services.Ingestion.repositories.dabberContext.entities;

public enum ImportStatus
{
    inProgress,
    completed,
    faulted
}

public class ImportHistoryEntity
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public ImportStatus Status { get; set; }
}