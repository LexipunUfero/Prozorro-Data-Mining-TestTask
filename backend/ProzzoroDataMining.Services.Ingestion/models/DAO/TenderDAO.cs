namespace ProzzoroDataMining.Services.Ingestion.models.DAO;



public class TenderDAO
{
    public string Id { get; set; }
    public string Status { get; set; }
    public List<ProcurementItemDAO> ProcurementItems { get; set; }
    public BudgetDAO Budget { get; set; }
    public string? Customer { get; set; }
    public List<string> Suppliers { get; set; }
    public List<BudgetDAO> Contracts { get; set; }
    public DateTime Created { get; set; }
    public DateTime Updated { get; set; }
}