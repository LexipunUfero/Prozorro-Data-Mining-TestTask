using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProzzoroDataMining.Domain.repository.entities;

namespace ProzzoroDataMining.Domain.context.configurations;

public class ContractConfigurations: IEntityTypeConfiguration<ContractEntity>
{
    public void Configure(EntityTypeBuilder<ContractEntity> builder)
    {
        builder.HasKey(x => x.Id);
        
        builder.HasOne(x => x.Tender)
            .WithMany(x => x.Contracts)
            .HasForeignKey(f => f.TenderId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();
        
    }
}