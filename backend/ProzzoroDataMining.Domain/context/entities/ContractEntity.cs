namespace ProzzoroDataMining.Domain.repository.entities;

public class ContractEntity
{
    public int Id { get; set; }
    public int TenderId { get; set; }
    public float Amount { get; set; }
    public string Currency { get; set; }

    #region dependencies

    public TenderEntity Tender { get; set; }

    #endregion
}