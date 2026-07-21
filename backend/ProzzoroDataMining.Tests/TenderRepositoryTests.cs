using Dapper;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using ProzzoroDataMining.Domain.context;
using ProzzoroDataMining.Services.Ingestion.models.DAO;
using ProzzoroDataMining.Services.Ingestion.models.definitions;
using ProzzoroDataMining.Services.Ingestion.repositories;
using Testcontainers.PostgreSql;
using Xunit;
using Assert = Xunit.Assert;

namespace ProzzoroDataMining.Tests;

public class TenderRepositoryTests: IAsyncLifetime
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
    public async Task Add_NoContracts()
    {
        var requestTemplates = new RequestTemplatesData();
        
        var customerRepository = new CustomerRepository(connectionFactory, requestTemplates);
        var procurementItemRepository = new ProcurementItemRepository(connectionFactory, requestTemplates);
        var supplierRepository = new SupplierRepository(connectionFactory, requestTemplates);
        var contractRepository = new ContractRepository(connectionFactory, requestTemplates);
        var tenderRepository = new TenderRepository(connectionFactory,requestTemplates, customerRepository,procurementItemRepository,supplierRepository, contractRepository);
        
       await tenderRepository.Add(new TenderDAO()
        {
            Budget = new BudgetDAO()
            {
                Amount = 10,
                Currency = "UAH",
            },
            Contracts = new List<BudgetDAO>(),
            Created = DateTime.UtcNow,
            Customer = "Customer",
            Id = Guid.NewGuid().ToString(),
            ProcurementItems = new List<ProcurementItemDAO>() {new ProcurementItemDAO(){Description = "test",Id="1"}},
            Status = "complete",
            Suppliers = new List<string>() {"Supplier"},
            Updated = DateTime.UtcNow,
        });
        
       Assert.True(true);
    }
}