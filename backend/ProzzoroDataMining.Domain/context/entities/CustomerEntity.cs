namespace ProzzoroDataMining.Domain.repository.entities;

public class CustomerEntity
{
    public int Id { get; set; }
    public string Name { get; set; }

    #region dependencies

    public List<TenderEntity> Tender { get; set; }
    

    #endregion
}