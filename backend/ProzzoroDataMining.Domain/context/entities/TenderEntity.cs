namespace ProzzoroDataMining.Domain.repository.entities;

public class TenderEntity
{
    public int Id  { get; set; }
    public string Status { get; set; }
    public float Budget { get; set; }
    public string BudgetCurrency  { get; set; }
    public int CustomerId { get; set; }
    public DateTime Created { get; set; }
    public DateTime Updated { get; set; }

    #region dependencies

    public List<ContractEntity> Contracts { get; set; }
    public List<ProcurementItemEntity> ProcurementItems { get; set; }
    public CustomerEntity Customer { get; set; }
    public List<SupplierEntity> Suppliers { get; set; }

    #endregion
}