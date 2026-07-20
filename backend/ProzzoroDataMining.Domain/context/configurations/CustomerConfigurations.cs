using System.Security.Cryptography.X509Certificates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProzzoroDataMining.Domain.repository.entities;

namespace ProzzoroDataMining.Domain.context.configurations;

public class CustomerConfigurations: IEntityTypeConfiguration<CustomerEntity>
{
    public void Configure(EntityTypeBuilder<CustomerEntity> builder)
    {
        builder.HasKey(x => x.Id);
        builder.HasIndex(el => el.Name).IsUnique();

    }
}