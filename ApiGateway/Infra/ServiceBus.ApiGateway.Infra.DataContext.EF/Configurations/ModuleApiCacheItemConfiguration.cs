using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    class ModuleApiCacheItemConfiguration : IEntityTypeConfiguration<ModuleApiCacheItem>
    {
        public void Configure(EntityTypeBuilder<ModuleApiCacheItem> builder)
        {
            builder.Property(p => p.CreatedAt).HasColumnType("datetime").HasDefaultValueSql("CONVERT(DATETIME,'19000101')").IsRequired();
            builder.Property(p => p.UpdatedAt).HasColumnType("datetime").HasDefaultValueSql("CONVERT(DATETIME,'19000101')").IsRequired();
            builder.Property(p => p.InputSelectorString).HasMaxLength(500).IsRequired();
        }
    }
}
