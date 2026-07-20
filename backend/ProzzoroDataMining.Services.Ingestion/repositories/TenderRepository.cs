using System.Data;
using Dapper;
using Npgsql;
using ProzzoroDataMining.Services.Ingestion.models.DAO;
using ProzzoroDataMining.Services.Ingestion.models.definitions;
using ProzzoroDataMining.Services.Ingestion.models.entities;
using ProzzoroDataMining.Services.Ingestion.repositories.dabberContext.context;
using ProzzoroDataMining.Services.Ingestion.repositories.interfaces;

namespace ProzzoroDataMining.Services.Ingestion.repositories;

public class TenderRepository : ITenderRepository
{
    private readonly NpgsqlDataSource factory;
    private readonly RequestTemplatesData requestTemplates;
    private readonly ICustomerRepository customerRepository;
    private readonly IProcurementItemRepository procurementItemRepository;
    private readonly ISupplierRepository supplierRepository;
    private readonly IContractRepository contractRepository;

    private Dictionary<string, int> procurementItems = new();
    private Dictionary<string, int> suppliers = new();
    private Dictionary<string, int> customers = new();

    private object _procurementItemLock = new();
    private object _supplierLock = new();
    private object _customerLock = new();

    public TenderRepository(NpgsqlDataSource factory,
        RequestTemplatesData requestTemplates,
        ICustomerRepository customerRepository,
        IProcurementItemRepository procurementItemRepository,
        ISupplierRepository supplierRepository,
        IContractRepository contractRepository)
    {
        this.factory = factory;
        this.requestTemplates = requestTemplates;
        this.customerRepository = customerRepository;
        this.procurementItemRepository = procurementItemRepository;
        this.supplierRepository = supplierRepository;
        this.contractRepository = contractRepository;
    }

    private async Task<int> GetProcurementItemId(ProcurementItemDAO model)
    {
        if (procurementItems.ContainsKey(model.Id))
        {
            return procurementItems[model.Id];
        }


        int id = await procurementItemRepository.Add(model);
        lock (_procurementItemLock)
        {
            procurementItems.Add(model.Id, id);
        }

        return id;
    }

    private async Task<int> GetCustomerId(string name)
    {
        if (customers.ContainsKey(name))
        {
            return customers[name];
        }


        int id = await customerRepository.Add(name);
        lock (_customerLock)
        {
            customers.Add(name, id);
        }

        return id;
    }

    private async Task<int> GetSupplierId(string name)
    {
        if (suppliers.ContainsKey(name))
        {
            return suppliers[name];
        }


        int id = await supplierRepository.Add(name);
        lock (_supplierLock)
        {
            suppliers.Add(name, id);
        }

        return id;
    }

    public async Task<int> Add(TenderDAO tender)
    {
        var tasks = new List<Task<int>>();

        tasks.Add(GetCustomerId(tender.Customer));
        foreach (var item in tender.ProcurementItems)
        {
            tasks.Add(GetProcurementItemId(item));
        }

        foreach (var supplier in tender.Suppliers)
        {
            tasks.Add(GetSupplierId(supplier));
        }


        await Task.WhenAll(tasks);

        var tenderEntity = new TenderInsertEntity()
        {
            Budget = tender.Budget.Amount,
            BudgetCurrency = tender.Budget.Currency,
            Created = tender.Created,
            CustomerId = tasks[0].Result,
            Status = tender.Status,
            TenderId = tender.Id,
            Updated = tender.Updated,
        };

        var itemEntity = new TenderXProcurementItemEntity()
        {
            ProcurementItemIds = tasks.Skip(1).Take(tender.ProcurementItems.Count).Select(el => el.Result).ToArray(),
        };

        var supplierEntity = new TenderXSupplierEntity()
        {
            SupplierIds = tasks.Skip(1 + tender.ProcurementItems.Count).Take(tender.Suppliers.Count)
                .Select(el => el.Result).ToArray(),
        };

        int tenderId = 0;
        await using (var connection = factory.CreateConnection())
        {
            await connection.OpenAsync();
            tenderId = await connection.ExecuteScalarAsync<int>(requestTemplates.Tender_Insert, tenderEntity);
            itemEntity.TenderId = tenderId;
            supplierEntity.TenderId = itemEntity.TenderId;
        }

        await using (var connection = factory.CreateConnection())
        {
            await connection.OpenAsync();
            await connection.ExecuteAsync(requestTemplates.TenderXProcurementItem_Insert, itemEntity);
        }

        await using (var connection = factory.CreateConnection())
        {
            await connection.OpenAsync();
            await connection.ExecuteAsync(requestTemplates.TenderXSupplier_Insert, supplierEntity);
        }

        tasks.Clear();
        foreach (var contract in tender.Contracts)
        {
            tasks.Add(contractRepository.Add(tenderId, contract));
        }

        await Task.WhenAll(tasks);
        return tenderId;
    }
}