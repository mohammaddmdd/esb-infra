using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    public class RequestCacheConfiguration : IEntityTypeConfiguration<RequestCache>
    {
        public void Configure(EntityTypeBuilder<RequestCache> builder)
        {
            builder.Property(p => p.CacheKey).HasMaxLength(500).IsRequired();
            builder.Property(p => p.RequestId).HasMaxLength(250).IsRequired();
            builder.Property(p => p.ContentType).HasMaxLength(50);
            builder.Property(p => p.ResponsHeader).HasMaxLength(500);
            builder.Property(p => p.ExpireDateTime).HasColumnType("datetime").IsRequired();
            builder.Property(p => p.UpdatedAt).HasColumnType("datetime").IsRequired();
            builder.Property(p => p.CreatedAt).HasColumnType("datetime").IsRequired();
            builder.Property(p => p.Id).HasDefaultValueSql("NEWSEQUENTIALID()");

            builder.HasIndex(m => m.ExpireDateTime)
             .HasDatabaseName("IX_RequestCache_ExpireDateTime").IsUnique(false);

            builder.HasIndex(m => m.CacheKey)
           .HasDatabaseName("IX_RequestCache_CacheKey").IsUnique(false);
        }
    }
}
