using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProzzoroDataMining.Domain.repository.entities;

namespace ProzzoroDataMining.Domain.context.configurations;

public class ProcurementItemConfiguration: IEntityTypeConfiguration<ProcurementItemEntity>
{
    public void Configure(EntityTypeBuilder<ProcurementItemEntity> builder)
    {
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => x.CPV).IsUnique();
        builder.HasMany(x => x.Tenders)
            .WithMany(x => x.ProcurementItems)
            .UsingEntity<Dictionary<string, object>>(
                "TenderXProcurementItem",
                j => j.HasOne<TenderEntity>()
                    .WithMany()
                    .HasForeignKey("TenderId"),
                j => j.HasOne<ProcurementItemEntity>()
                    .WithMany()
                    .HasForeignKey("ProcurementItemId"),
                j =>
                {
                    j.HasKey("TenderId", "ProcurementItemId");
                });
    }
}