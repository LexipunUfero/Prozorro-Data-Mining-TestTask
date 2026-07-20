namespace ProzzoroDataMining.Services.Ingestion.models.DTO;

public class SupplierAwardDTO
{
    public List<SupplierDTO>? Suppliers { get; set; }
    public string Status { get; set; } = default;
}