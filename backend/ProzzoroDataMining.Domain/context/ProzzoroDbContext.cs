using Microsoft.EntityFrameworkCore;
using ProzzoroDataMining.Domain.context.configurations;
using ProzzoroDataMining.Domain.repository.entities;

namespace ProzzoroDataMining.Domain.context;

public class ProzzoroDbContext : DbContext
{
    public DbSet<ContractEntity> Contracts { get; set; }
    public DbSet<CustomerEntity> Customers { get; set; }
    public DbSet<ImportHistoryEntity> ImportHistories { get; set; }
    public DbSet<ProcurementItemEntity> ProcurementItems { get; set; }
    public DbSet<SupplierEntity> Suppliers { get; set; }
    public DbSet<TenderEntity> Tenders { get; set; }

    public ProzzoroDbContext(DbContextOptions<ProzzoroDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ContractConfigurations).Assembly);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CustomerConfigurations).Assembly);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ImportHistoryConfiguration).Assembly);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ProcurementItemConfiguration).Assembly);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SupplierConfiguration).Assembly);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TenderConfiguration).Assembly);
    }
}