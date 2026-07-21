using Dapper;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using ProzzoroDataMining.Domain.context;
using ProzzoroDataMining.Domain.repository.entities.MaterializedTables;
using ProzzoroDataMining.Services.Ingestion.models.DAO;
using ProzzoroDataMining.Services.Ingestion.models.definitions;
using ProzzoroDataMining.Services.Ingestion.repositories;
using Testcontainers.PostgreSql;

namespace ProzzoroDataMining.Tests;

public class AnalyticsRepositoryTests: IAsyncLifetime
{
    private readonly PostgreSqlContainer dbContainer = new PostgreSqlBuilder()
        .WithImage("postgres:16")
        .WithDatabase("test_db")
        .WithUsername("postgres")
        .WithPassword("postgres")
        .Build();

    private NpgsqlDataSource connectionFactory = default;

    public async Task InitializeAsync()
    {
        await dbContainer.StartAsync();
        connectionFactory = NpgsqlDataSource.Create(dbContainer.GetConnectionString());

        var options = new DbContextOptionsBuilder<ProzzoroDbContext>()
            .UseNpgsql(dbContainer.GetConnectionString())
            .Options;
        await using var context = new ProzzoroDbContext(options);
        await context.Database.MigrateAsync();
    }

    public async Task DisposeAsync()
    {
        await dbContainer.DisposeAsync();
    }

    [Fact]
    public async Task Get_TopCustomers_Calculation()
    {
        var requestTemplates = new RequestTemplatesData();

        var customerRepository = new CustomerRepository(connectionFactory, requestTemplates);
        var procurementItemRepository = new ProcurementItemRepository(connectionFactory, requestTemplates);
        var supplierRepository = new SupplierRepository(connectionFactory, requestTemplates);
        var contractRepository = new ContractRepository(connectionFactory, requestTemplates);
        var tenderRepository = new TenderRepository(connectionFactory, requestTemplates, customerRepository,
            procurementItemRepository, supplierRepository, contractRepository);

        await tenderRepository.Add(new TenderDAO()
        {
            Budget = new BudgetDAO()
            {
                Amount = 10,
                Currency = "UAH",
            },
            Contracts = new List<BudgetDAO>()
            {
                new BudgetDAO() { Amount = 10, Currency = "UAH" },
                new BudgetDAO() { Amount = 10, Currency = "UAH" },
            },
            Created = DateTime.UtcNow,
            Customer = "Customer",
            Id = Guid.NewGuid().ToString(),
            ProcurementItems = new List<ProcurementItemDAO>()
                { new ProcurementItemDAO() { Description = "test", Id = "1" } },
            Status = "complete",
            Suppliers = new List<string>() { "Supplier" },
            Updated = DateTime.UtcNow,
        });

        await tenderRepository.Add(new TenderDAO()
        {
            Budget = new BudgetDAO()
            {
                Amount = 10,
                Currency = "UAH",
            },
            Contracts = new List<BudgetDAO>()
            {
                new BudgetDAO() { Amount = 10, Currency = "UAH" },
                new BudgetDAO() { Amount = 10, Currency = "UAH" },
            },
            Created = DateTime.UtcNow,
            Customer = "Customer",
            Id = Guid.NewGuid().ToString(),
            ProcurementItems = new List<ProcurementItemDAO>()
                { new ProcurementItemDAO() { Description = "test", Id = "1" } },
            Status = "complete",
            Suppliers = new List<string>() { "Supplier" },
            Updated = DateTime.UtcNow,
        });

        await using (var connection = await connectionFactory.OpenConnectionAsync())
        {
            await connection.ExecuteAsync("REFRESH MATERIALIZED VIEW CONCURRENTLY \"TopCustomers\";");
        }

        await using (var connection = await connectionFactory.OpenConnectionAsync())
        {
            var customers = await connection.QueryAsync<TopCustomersView>(
                "SELECT * FROM \"TopCustomers\" ORDER BY \"Sum\" DESC LIMIT 5");
            Assert.True(customers.Count() == 1 && customers.First().Sum == 40);
        }
    }

    [Fact]
    public async Task Get_TopSuppliers_Calculation()
    {
        var requestTemplates = new RequestTemplatesData();

        var customerRepository = new CustomerRepository(connectionFactory, requestTemplates);
        var procurementItemRepository = new ProcurementItemRepository(connectionFactory, requestTemplates);
        var supplierRepository = new SupplierRepository(connectionFactory, requestTemplates);
        var contractRepository = new ContractRepository(connectionFactory, requestTemplates);
        var tenderRepository = new TenderRepository(connectionFactory, requestTemplates, customerRepository,
            procurementItemRepository, supplierRepository, contractRepository);

        await tenderRepository.Add(new TenderDAO()
        {
            Budget = new BudgetDAO()
            {
                Amount = 10,
                Currency = "UAH",
            },
            Contracts = new List<BudgetDAO>()
            {
                new BudgetDAO() { Amount = 10, Currency = "UAH" },
                new BudgetDAO() { Amount = 10, Currency = "UAH" },
            },
            Created = DateTime.UtcNow,
            Customer = "Customer",
            Id = Guid.NewGuid().ToString(),
            ProcurementItems = new List<ProcurementItemDAO>()
                { new ProcurementItemDAO() { Description = "test", Id = "1" } },
            Status = "complete",
            Suppliers = new List<string>() { "Supplier" },
            Updated = DateTime.UtcNow,
        });

        await tenderRepository.Add(new TenderDAO()
        {
            Budget = new BudgetDAO()
            {
                Amount = 10,
                Currency = "UAH",
            },
            Contracts = new List<BudgetDAO>()
            {
                new BudgetDAO() { Amount = 10, Currency = "UAH" },
                new BudgetDAO() { Amount = 10, Currency = "UAH" },
            },
            Created = DateTime.UtcNow,
            Customer = "Customer",
            Id = Guid.NewGuid().ToString(),
            ProcurementItems = new List<ProcurementItemDAO>()
                { new ProcurementItemDAO() { Description = "test", Id = "1" } },
            Status = "complete",
            Suppliers = new List<string>() { "Supplier" },
            Updated = DateTime.UtcNow,
        });

        await using (var connection = await connectionFactory.OpenConnectionAsync())
        {
            await connection.ExecuteAsync("REFRESH MATERIALIZED VIEW CONCURRENTLY \"TopSuppliers\";");
        }

        await using (var connection = await connectionFactory.OpenConnectionAsync())
        {
            var suppliers = await connection.QueryAsync<TopSuppliersView>(
                "SELECT * FROM \"TopSuppliers\" ORDER BY \"Sum\" DESC LIMIT 5");

            Assert.True(suppliers.Count() == 1 && suppliers.First().Sum == 40);
        }
    }

    [Fact]
    public async Task Get_TotalEconomy_Calculation()
    {
        var requestTemplates = new RequestTemplatesData();

        var customerRepository = new CustomerRepository(connectionFactory, requestTemplates);
        var procurementItemRepository = new ProcurementItemRepository(connectionFactory, requestTemplates);
        var supplierRepository = new SupplierRepository(connectionFactory, requestTemplates);
        var contractRepository = new ContractRepository(connectionFactory, requestTemplates);
        var tenderRepository = new TenderRepository(connectionFactory, requestTemplates, customerRepository,
            procurementItemRepository, supplierRepository, contractRepository);

        await tenderRepository.Add(new TenderDAO()
        {
            Budget = new BudgetDAO()
            {
                Amount = 30,
                Currency = "UAH",
            },
            Contracts = new List<BudgetDAO>()
            {
                new BudgetDAO() { Amount = 10, Currency = "UAH" },
                new BudgetDAO() { Amount = 10, Currency = "UAH" },
            },
            Created = DateTime.UtcNow,
            Customer = "Customer",
            Id = Guid.NewGuid().ToString(),
            ProcurementItems = new List<ProcurementItemDAO>()
                { new ProcurementItemDAO() { Description = "test", Id = "1" } },
            Status = "complete",
            Suppliers = new List<string>() { "Supplier" },
            Updated = DateTime.UtcNow,
        });

        await tenderRepository.Add(new TenderDAO()
        {
            Budget = new BudgetDAO()
            {
                Amount = 30,
                Currency = "UAH",
            },
            Contracts = new List<BudgetDAO>()
            {
                new BudgetDAO() { Amount = 10, Currency = "UAH" },
                new BudgetDAO() { Amount = 10, Currency = "UAH" },
            },
            Created = DateTime.UtcNow,
            Customer = "Customer",
            Id = Guid.NewGuid().ToString(),
            ProcurementItems = new List<ProcurementItemDAO>()
                { new ProcurementItemDAO() { Description = "test", Id = "1" } },
            Status = "complete",
            Suppliers = new List<string>() { "Supplier" },
            Updated = DateTime.UtcNow,
        });

        await using (var connection = await connectionFactory.OpenConnectionAsync())
        {
            await connection.ExecuteAsync("REFRESH MATERIALIZED VIEW \"TotalEconomy\";");
        }

        await using (var connection = await connectionFactory.OpenConnectionAsync())
        {
            var savedMoney = await connection.QueryFirstAsync<TotalEconomyView>(
                "SELECT * FROM \"TotalEconomy\"");

            Assert.True(savedMoney.TotalSum == 20);
        }
    }

    [Fact]
    public async Task Get_TopCustomers_CurrencyConflict()
    {
        var requestTemplates = new RequestTemplatesData();

        var customerRepository = new CustomerRepository(connectionFactory, requestTemplates);
        var procurementItemRepository = new ProcurementItemRepository(connectionFactory, requestTemplates);
        var supplierRepository = new SupplierRepository(connectionFactory, requestTemplates);
        var contractRepository = new ContractRepository(connectionFactory, requestTemplates);
        var tenderRepository = new TenderRepository(connectionFactory, requestTemplates, customerRepository,
            procurementItemRepository, supplierRepository, contractRepository);

                await tenderRepository.Add(new TenderDAO()
        {
            Budget = new BudgetDAO()
            {
                Amount = 10,
                Currency = "UAH",
            },
            Contracts = new List<BudgetDAO>()
            {
                new BudgetDAO() { Amount = 10, Currency = "UAH" },
                new BudgetDAO() { Amount = 10, Currency = "Other" },
            },
            Created = DateTime.UtcNow,
            Customer = "Customer",
            Id = Guid.NewGuid().ToString(),
            ProcurementItems = new List<ProcurementItemDAO>()
                { new ProcurementItemDAO() { Description = "test", Id = "1" } },
            Status = "complete",
            Suppliers = new List<string>() { "Supplier" },
            Updated = DateTime.UtcNow,
        });

        await tenderRepository.Add(new TenderDAO()
        {
            Budget = new BudgetDAO()
            {
                Amount = 10,
                Currency = "UAH",
            },
            Contracts = new List<BudgetDAO>()
            {
                new BudgetDAO() { Amount = 10, Currency = "UAH" },
                new BudgetDAO() { Amount = 10, Currency = "UAH" },
            },
            Created = DateTime.UtcNow,
            Customer = "Customer",
            Id = Guid.NewGuid().ToString(),
            ProcurementItems = new List<ProcurementItemDAO>()
                { new ProcurementItemDAO() { Description = "test", Id = "1" } },
            Status = "complete",
            Suppliers = new List<string>() { "Supplier" },
            Updated = DateTime.UtcNow,
        });

        await using (var connection = await connectionFactory.OpenConnectionAsync())
        {
            await connection.ExecuteAsync("REFRESH MATERIALIZED VIEW CONCURRENTLY \"TopCustomers\";");
        }

        await using (var connection = await connectionFactory.OpenConnectionAsync())
        {
            var customers = await connection.QueryAsync<TopCustomersView>(
                "SELECT * FROM \"TopCustomers\" ORDER BY \"Sum\" DESC LIMIT 5");
            Assert.True(customers.Count() == 1 && customers.First().Sum == 30);
        }
    }

    [Fact]
    public async Task Get_TopSuppliers_CurrencyConflict()
    {
        var requestTemplates = new RequestTemplatesData();

        var customerRepository = new CustomerRepository(connectionFactory, requestTemplates);
        var procurementItemRepository = new ProcurementItemRepository(connectionFactory, requestTemplates);
        var supplierRepository = new SupplierRepository(connectionFactory, requestTemplates);
        var contractRepository = new ContractRepository(connectionFactory, requestTemplates);
        var tenderRepository = new TenderRepository(connectionFactory, requestTemplates, customerRepository,
            procurementItemRepository, supplierRepository, contractRepository);

        await tenderRepository.Add(new TenderDAO()
        {
            Budget = new BudgetDAO()
            {
                Amount = 10,
                Currency = "UAH",
            },
            Contracts = new List<BudgetDAO>()
            {
                new BudgetDAO() { Amount = 10, Currency = "UAH" },
                new BudgetDAO() { Amount = 10, Currency = "UAH" },
            },
            Created = DateTime.UtcNow,
            Customer = "Customer",
            Id = Guid.NewGuid().ToString(),
            ProcurementItems = new List<ProcurementItemDAO>()
                { new ProcurementItemDAO() { Description = "test", Id = "1" } },
            Status = "complete",
            Suppliers = new List<string>() { "Supplier" },
            Updated = DateTime.UtcNow,
        });

        await tenderRepository.Add(new TenderDAO()
        {
            Budget = new BudgetDAO()
            {
                Amount = 10,
                Currency = "UAH",
            },
            Contracts = new List<BudgetDAO>()
            {
                new BudgetDAO() { Amount = 10, Currency = "UAH" },
                new BudgetDAO() { Amount = 10, Currency = "Other" },
            },
            Created = DateTime.UtcNow,
            Customer = "Customer",
            Id = Guid.NewGuid().ToString(),
            ProcurementItems = new List<ProcurementItemDAO>()
                { new ProcurementItemDAO() { Description = "test", Id = "1" } },
            Status = "complete",
            Suppliers = new List<string>() { "Supplier" },
            Updated = DateTime.UtcNow,
        });

        await using (var connection = await connectionFactory.OpenConnectionAsync())
        {
            await connection.ExecuteAsync("REFRESH MATERIALIZED VIEW CONCURRENTLY \"TopSuppliers\";");
        }

        await using (var connection = await connectionFactory.OpenConnectionAsync())
        {
            var suppliers = await connection.QueryAsync<TopSuppliersView>(
                "SELECT * FROM \"TopSuppliers\" ORDER BY \"Sum\" DESC LIMIT 5");

            Assert.True(suppliers.Count() == 1 && suppliers.First().Sum == 30);
        }
    }

    [Fact]
    public async Task Get_TotalEconomy_CurrencyConflict()
    {
        var requestTemplates = new RequestTemplatesData();

        var customerRepository = new CustomerRepository(connectionFactory, requestTemplates);
        var procurementItemRepository = new ProcurementItemRepository(connectionFactory, requestTemplates);
        var supplierRepository = new SupplierRepository(connectionFactory, requestTemplates);
        var contractRepository = new ContractRepository(connectionFactory, requestTemplates);
        var tenderRepository = new TenderRepository(connectionFactory, requestTemplates, customerRepository,
            procurementItemRepository, supplierRepository, contractRepository);

        await tenderRepository.Add(new TenderDAO()
        {
            Budget = new BudgetDAO()
            {
                Amount = 30,
                Currency = "UAH",
            },
            Contracts = new List<BudgetDAO>()
            {
                new BudgetDAO() { Amount = 10, Currency = "UAH" },
                new BudgetDAO() { Amount = 10, Currency = "UAH" },
            },
            Created = DateTime.UtcNow,
            Customer = "Customer",
            Id = Guid.NewGuid().ToString(),
            ProcurementItems = new List<ProcurementItemDAO>()
                { new ProcurementItemDAO() { Description = "test", Id = "1" } },
            Status = "complete",
            Suppliers = new List<string>() { "Supplier" },
            Updated = DateTime.UtcNow,
        });

        await tenderRepository.Add(new TenderDAO()
        {
            Budget = new BudgetDAO()
            {
                Amount = 30,
                Currency = "Other",
            },
            Contracts = new List<BudgetDAO>()
            {
                new BudgetDAO() { Amount = 10, Currency = "UAH" },
                new BudgetDAO() { Amount = 10, Currency = "UAH" },
            },
            Created = DateTime.UtcNow,
            Customer = "Customer",
            Id = Guid.NewGuid().ToString(),
            ProcurementItems = new List<ProcurementItemDAO>()
                { new ProcurementItemDAO() { Description = "test", Id = "1" } },
            Status = "complete",
            Suppliers = new List<string>() { "Supplier" },
            Updated = DateTime.UtcNow,
        });

        await using (var connection = await connectionFactory.OpenConnectionAsync())
        {
            await connection.ExecuteAsync("REFRESH MATERIALIZED VIEW \"TotalEconomy\";");
        }

        await using (var connection = await connectionFactory.OpenConnectionAsync())
        {
            var savedMoney = await connection.QueryFirstAsync<TotalEconomyView>(
                "SELECT * FROM \"TotalEconomy\"");

            Assert.True(savedMoney.TotalSum == 10);
        }
    }
}