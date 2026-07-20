using ProzzoroDataMining.Services.Ingestion.models.DAO;

namespace ProzzoroDataMining.Services.Ingestion.models.definitions;

public class TendersFilterData
{
    public string Status { get; set; }
    public int YearCreated { get; set; }
    public int MonthCreated { get; set; }
    public string ProcurementId { get; set; }
}