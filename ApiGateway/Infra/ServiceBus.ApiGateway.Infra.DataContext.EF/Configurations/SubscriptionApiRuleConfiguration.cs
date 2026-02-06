using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    public class SubscriptionApiRuleConfiguration : IEntityTypeConfiguration<SubscriptionApiRule>
    {
        public void Configure(EntityTypeBuilder<SubscriptionApiRule> builder)
        {
            builder.HasIndex(a => new { a.SubscriptionApiId, a.PeriodType })
                .HasDatabaseName("IX_SubscriptionApiActionId&PeriodType").IsUnique();

            builder.Property(p => p.CreatedAt).HasColumnType("datetime").HasDefaultValueSql("getdate()").IsRequired();
            builder.Property(p => p.UpdatedAt).HasColumnType("datetime").HasDefaultValueSql("getdate()").IsRequired();
            builder.Property(p => p.CreatedBy).HasDefaultValue("0");
            builder.Property(p => p.UpdatedBy).HasDefaultValue("0");
            builder.Property(p => p.Version).HasDefaultValue("0");
        }
    }
}
