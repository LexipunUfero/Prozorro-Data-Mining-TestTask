using Dapper;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using ProzzoroDataMining.Domain.context;
using ProzzoroDataMining.Services.Ingestion.models.definitions;
using ProzzoroDataMining.Services.Ingestion.repositories;
using Testcontainers.PostgreSql;
using Xunit;

namespace ProzzoroDataMining.Tests;

public class SupplierRepositoryTests: IAsyncLifetime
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
    public async Task Add_Duplication()
    {
        var requestTemplates = new RequestTemplatesData();
        
        var supplierRepository = new SupplierRepository(connectionFactory, requestTemplates);
        
        var supplier1Id = await supplierRepository.Add("Supplier");
        var supplier2Id = await supplierRepository.Add("Supplier");
        
        await using var connection = await connectionFactory.OpenConnectionAsync();
        var customersCount = await connection.QuerySingleAsync<int>(
            "SELECT COUNT(*) FROM \"Suppliers\"");
        
        Assert.Equal(1, customersCount);
        Assert.Equal(supplier1Id, supplier2Id);
    }
}