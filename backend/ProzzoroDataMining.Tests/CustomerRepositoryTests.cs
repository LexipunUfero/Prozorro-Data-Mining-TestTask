using Dapper;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using ProzzoroDataMining.Domain.context;
using ProzzoroDataMining.Services.Ingestion.models.definitions;
using ProzzoroDataMining.Services.Ingestion.repositories;
using Testcontainers.PostgreSql;
using Xunit;
using Assert = Xunit.Assert;

namespace ProzzoroDataMining.Tests;

public class CustomerRepositoryTests: IAsyncLifetime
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
        
        var customerRepository = new CustomerRepository(connectionFactory, requestTemplates);
        
        var customer1Id = await customerRepository.Add("Customer");
        var customer2Id = await customerRepository.Add("Customer");
        
        await using var connection = await connectionFactory.OpenConnectionAsync();
        var customersCount = await connection.QuerySingleAsync<int>(
            "SELECT COUNT(*) FROM \"Customers\"");
        
        Assert.Equal(1, customersCount);
        Assert.Equal(customer1Id, customer2Id);
    }
}