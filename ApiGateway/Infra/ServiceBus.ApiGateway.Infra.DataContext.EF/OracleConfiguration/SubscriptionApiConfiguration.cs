using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{
    public class SubscriptionApiConfiguration : IEntityTypeConfiguration<SubscriptionApi>
    {
        public void Configure(EntityTypeBuilder<SubscriptionApi> builder)
        {
            builder.HasIndex(a => new { a.SubscriptionId, a.ModuleApiId })
                .HasDatabaseName("IX_SubscriptionId_ApiActionId").IsUnique().IsClustered(false);

            builder.HasMany(s => s.SubscriptionApiRules)
                .WithOne(c => c.SubscriptionApi)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(s => s.Prices)
                .WithOne(c => c.SubscriptionApi)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasMany(s => s.BusinessRuleMaps)
                .WithOne(c => c.SubscriptionApi)
                .OnDelete(DeleteBehavior.Cascade);
            builder.Property(p => p.CreatedAt).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired().HasDefaultValueSql("LOCALTIMESTAMP");
            builder.Property(p => p.UpdatedAt).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired().HasDefaultValueSql("LOCALTIMESTAMP");
            builder.Property(p => p.CreatedBy).HasDefaultValue("0");
            builder.Property(p => p.UpdatedBy).HasDefaultValue("0");
            builder.Property(p => p.Version).HasDefaultValue("0");
            builder.Property(p => p.IsActive).IsRequired().HasDefaultValue<bool>(false);
            builder.Property(p => p.IsResponseSignMandatory).HasDefaultValue<bool>(false);
            builder.Property(p => p.IsRequestEncryptionMandatory).HasDefaultValue<bool>(false);
            builder.Property(p => p.IsResponseEncryptionMandatory).HasDefaultValue<bool>(false);
        }
    }
}
