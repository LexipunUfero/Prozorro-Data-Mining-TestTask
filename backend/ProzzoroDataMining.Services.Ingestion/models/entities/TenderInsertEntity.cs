using ProzzoroDataMining.Services.Ingestion.models.DAO;

namespace ProzzoroDataMining.Services.Ingestion.models.entities;

public class TenderInsertEntity
{
    public string TenderId { get; set; }
    public string Status { get; set; }
    public int[] ProcurementItemIds { get; set; }
    public float Budget { get; set; }
    public string BudgetCurrency { get; set; }
    public int CustomerId { get; set; }
    public int[] SupplierIds { get; set; }
    public int[] ContractIds { get; set; }
    public DateTime Created { get; set; }
    public DateTime Updated { get; set; }
}