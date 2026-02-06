using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    class HeaderConfiguration : IEntityTypeConfiguration<Header>
    {
        public void Configure(EntityTypeBuilder<Header> builder)
        {
            builder.Property(p => p.CreatedAt).HasColumnType("datetime").IsRequired().HasDefaultValueSql("CONVERT(DATETIME, '19000101')");
            builder.Property(p => p.UpdatedAt).HasColumnType("datetime").IsRequired().HasDefaultValueSql("CONVERT(DATETIME, '19000101')");
            builder.Property(p => p.CreatedBy).HasDefaultValueSql("0");
            builder.Property(p => p.UpdatedBy).HasDefaultValueSql("0");
            builder.Property(p => p.Version).HasDefaultValueSql("0");
            builder.HasIndex(p => p.ModuleId).HasDatabaseName("IX_ModuleId");
            builder.HasIndex(p => p.ModuleApiId).HasDatabaseName("IX_ModuleApiId");
            builder.HasIndex(p => p.ModuleApiStepId).HasDatabaseName("IX_ModuleApiStepId");
            builder.Property(p => p.IsActive).HasDefaultValue<bool>(true).IsRequired();
            builder.Property(p => p.OutgoingName).HasMaxLength(3999);
        }
    }
}
