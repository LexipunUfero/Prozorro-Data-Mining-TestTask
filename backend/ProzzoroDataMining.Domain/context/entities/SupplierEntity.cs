namespace ProzzoroDataMining.Domain.repository.entities;

public class SupplierEntity
{
    public int Id { get; set; }
    public string Name { get; set; }

    #region dependencies

    public List<TenderEntity> Tenders { get; set; }

    #endregion
}