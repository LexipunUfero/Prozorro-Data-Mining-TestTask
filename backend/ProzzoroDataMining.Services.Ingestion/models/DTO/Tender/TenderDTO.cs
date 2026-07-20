namespace ProzzoroDataMining.Services.Ingestion.models.DTO;

public class TenderDTO
{
    public string Id { get; set; } = default;
    public string Status { get; set; } = default;
    public List<ProcurementItemsDTO>? Items { get; set; }
    public BudgetDTO? Value { get; set; }
    public CustomerDTO? ProcuringEntity { get; set; }
    public List<ContractDTO>? Contracts { get; set; }
    public List<SupplierAwardDTO>? Awards { get; set; }
    public DateTime? DateCreated { get; set; }
    public DateTime? Date { get; set; }
}