namespace ProzzoroDataMining.Services.Ingestion.models.DTO;

public class ContractDTO
{
    public BudgetDTO? Value  { get; set; }
    public string Status { get; set; } = default;
}