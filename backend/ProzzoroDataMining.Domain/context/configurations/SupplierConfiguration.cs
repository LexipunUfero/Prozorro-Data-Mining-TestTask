using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProzzoroDataMining.Domain.repository.entities;

namespace ProzzoroDataMining.Domain.context.configurations;

public class SupplierConfiguration: IEntityTypeConfiguration<SupplierEntity>
{
    public void Configure(EntityTypeBuilder<SupplierEntity> builder)
    {
        builder.HasKey(x => x.Id);

        builder.HasIndex(el => el.Name).IsUnique();
        
        builder.HasMany(x => x.Tenders)
            .WithMany(x => x.Suppliers)
            .UsingEntity<Dictionary<string, object>>(
                "TenderXSupplier",
                j => j.HasOne<TenderEntity>()
                    .WithMany()
                    .HasForeignKey("TenderId"),
                j => j.HasOne<SupplierEntity>()
                    .WithMany()
                    .HasForeignKey("SupplierId"),
                j =>
                {
                    j.HasKey("TenderId", "SupplierId");
                });
    }
}