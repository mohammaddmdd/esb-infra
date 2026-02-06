using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    public class ModuleApiInputOutputTypeConfiguration : IEntityTypeConfiguration<ModuleApiInputOutputType>
    {

        public void Configure(EntityTypeBuilder<ModuleApiInputOutputType> builder)
        {

            builder.Property(p => p.Description).HasMaxLength(4000);
            builder.HasIndex(m => m.IsActive)
                .HasDatabaseName("IX_ModuleApiInputOutputType_IsActive").IsUnique(false);
            builder.HasIndex(m => m.IsOutput)
                .HasDatabaseName("IX_ModuleApiInputOutputType_IsOutput").IsUnique(false);
            builder.Property(p => p.CreatedAt).HasColumnType("datetime").IsRequired();
            builder.Property(p => p.UpdatedAt).HasColumnType("datetime").IsRequired();
            builder.Property(p => p.IsOutput).HasDefaultValueSql("0");

        }
    }
}
