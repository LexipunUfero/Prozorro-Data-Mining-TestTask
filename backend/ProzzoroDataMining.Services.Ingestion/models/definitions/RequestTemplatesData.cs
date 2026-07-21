using ProzzoroDataMining.Services.Ingestion.models.DAO;
using ProzzoroDataMining.Services.Ingestion.models.entities;
using ProzzoroDataMining.Services.Ingestion.repositories.dabberContext.entities;

namespace ProzzoroDataMining.Services.Ingestion.models.definitions;

public class RequestTemplatesData
{
    #region ImportHistory

    public string ImportHistory_Insert { get; } =
        $"INSERT INTO \"ImportHistories\" (\"Date\", \"Status\") VALUES (@{nameof(ImportHistoryEntity.Date)}, @{nameof(ImportHistoryEntity.Status)})";

    public string ImportHistory_Update { get; } =
        $"UPDATE \"ImportHistories\" SET \"Status\" = @{nameof(ImportHistoryEntity.Status)} WHERE \"Id\" = @{nameof(ImportHistoryEntity.Id)}";

    public string ImportHistory_Get { get; } =
        $"SELECT \"Id\" as {nameof(ImportHistoryEntity.Id)}, \"Date\" as {nameof(ImportHistoryEntity.Date)}, \"Status\" as {nameof(ImportHistoryEntity.Status)} FROM \"ImportHistories\"";

    #endregion

    #region ProcurementItem

    public string ProcurementItem_Insert { get; } =
        $"INSERT INTO \"ProcurementItems\" (\"CPV\", \"Description\") VALUES (@{nameof(ProcurementItemDAO.Id)}, @{nameof(ProcurementItemDAO.Description)}) RETURNING \"Id\"";

    public string ProcurementItem_GetId { get; } =
        $"SELECT \"Id\" FROM  \"ProcurementItems\" WHERE \"CPV\" = @{nameof(ProcurementItemDAO.Id)} LIMIT 1";

    #endregion

    #region Customer

    public string Customer_Insert { get; } = $"INSERT INTO \"Customers\" (\"Name\") VALUES (@{nameof(CustomerEntity.Name)}) RETURNING \"Id\";";
    public string Customer_GetId { get; } = $"SELECT \"Id\" FROM  \"Customers\" WHERE \"Name\" = @{nameof(CustomerEntity.Name)}  LIMIT 1";

    #endregion

    #region Supplier

    public string Supplier_Insert { get; } = $"INSERT INTO \"Suppliers\" (\"Name\") VALUES (@{nameof(SupplierEntity.Name)}) RETURNING \"Id\";";
    public string Supplier_GetId { get; } = $"SELECT \"Id\" FROM  \"Suppliers\" WHERE \"Name\" = @{nameof(SupplierEntity.Name)} Limit 1";

    #endregion

    #region Contract

    public string Contract_Insert { get; } = $"INSERT INTO \"Contracts\" (\"Amount\", \"Currency\", \"TenderId\") VALUES (@{nameof(ContractEntity.Amount)}, @{nameof(ContractEntity.Currency)}, @{nameof(ContractEntity.TenderId)}) RETURNING \"Id\";";

    #endregion

    #region Tender
    
    public string Tender_Insert { get; } = $"INSERT INTO \"Tenders\" (\"Budget\", \"Created\", \"Status\", \"Updated\", \"BudgetCurrency\", \"CustomerId\") VALUES (@{nameof(TenderInsertEntity.Budget)}, @{nameof(TenderInsertEntity.Created)}, @{nameof(TenderInsertEntity.Status)}, @{nameof(TenderInsertEntity.Updated)}, @{nameof(TenderInsertEntity.BudgetCurrency)}, @{nameof(TenderInsertEntity.CustomerId)}) RETURNING \"Id\";";
    public string TenderXSupplier_Insert { get; } = $"INSERT INTO \"TenderXSupplier\" (\"TenderId\", \"SupplierId\") SELECT @{nameof(TenderXSupplierEntity.TenderId)}, \"SupplierId\" FROM UNNEST(@{nameof(TenderXSupplierEntity.SupplierIds)}) as \"SupplierId\"";
    public string TenderXProcurementItem_Insert { get; } = $" INSERT INTO \"TenderXProcurementItem\" (\"TenderId\", \"ProcurementItemId\") SELECT @{nameof(TenderXProcurementItemEntity.TenderId)}, \"ProcurementItemId\" FROM UNNEST(@{nameof(TenderXProcurementItemEntity.ProcurementItemIds)}) as \"ProcurementItemId\"";
    #endregion

    #region MaterializedTables

    public string AnaliticMaterializedTables_Refersh { get; } = """
                                                                REFRESH MATERIALIZED VIEW CONCURRENTLY "TopCustomers";
                                                                REFRESH MATERIALIZED VIEW CONCURRENTLY "TopSuppliers";
                                                                REFRESH MATERIALIZED VIEW "TotalEconomy";
                                                                """;

    #endregion
}