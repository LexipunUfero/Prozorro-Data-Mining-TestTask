using Dapper;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using ProzzoroDataMining.Domain.context;
using ProzzoroDataMining.Services.Ingestion.models.DAO;
using ProzzoroDataMining.Services.Ingestion.models.definitions;
using ProzzoroDataMining.Services.Ingestion.repositories;
using Testcontainers.PostgreSql;
using Xunit;

namespace ProzzoroDataMining.Tests;

public class ProcurementItemRepositoryTests: IAsyncLifetime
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
        
        var itemRepository = new ProcurementItemRepository(connectionFactory, requestTemplates);
        
        var item1Id = await itemRepository.Add(new ProcurementItemDAO(){ Description = "test", Id = "1"});
        var item2Id = await itemRepository.Add(new ProcurementItemDAO(){ Description = "test2", Id = "1"});
        
        await using var connection = await connectionFactory.OpenConnectionAsync();
        var customersCount = await connection.QuerySingleAsync<int>(
            "SELECT COUNT(*) FROM \"ProcurementItems\"");
        
        Assert.Equal(1, customersCount);
        Assert.Equal(item1Id, item2Id);
    }
}