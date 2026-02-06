using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{

    public class SubscriptionEndpointConfiguration : IEntityTypeConfiguration<SubscriptionEndpoint>
    {
        public void Configure(EntityTypeBuilder<SubscriptionEndpoint> builder)
        {

            builder.HasIndex(a => new { a.SubscriptionId, a.ModuleEndPointId })
                .HasDatabaseName("IX_SubscriptionId_ApiEndpointId").IsUnique().IsClustered(false);

            builder.Property(p => p.CreatedAt).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired().HasDefaultValueSql("LOCALTIMESTAMP");
            builder.Property(p => p.UpdatedAt).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired().HasDefaultValueSql("LOCALTIMESTAMP");
            builder.Property(p => p.CreatedBy).HasDefaultValue("0").IsRequired();
            builder.Property(p => p.UpdatedBy).HasDefaultValue("0").IsRequired();
            builder.Property(p => p.Version).HasDefaultValue("0").IsRequired();
        }
    }
}