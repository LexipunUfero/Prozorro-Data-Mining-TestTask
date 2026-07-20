namespace ProzzoroDataMining.Domain.repository.entities;

public class ProcurementItemEntity
{
    public int Id { get; set; }
    public string CPV { get; set; }
    public string Description { get; set; }

    #region dependencies

    public List<TenderEntity> Tenders { get; set; }

    #endregion
}