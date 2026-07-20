using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProzzoroDataMining.Domain.repository.entities;

namespace ProzzoroDataMining.Domain.context.configurations;

public class ImportHistoryConfiguration: IEntityTypeConfiguration<ImportHistoryEntity>
{
    public void Configure(EntityTypeBuilder<ImportHistoryEntity> builder)
    {
        builder.HasKey(x => x.Id);
    }
}