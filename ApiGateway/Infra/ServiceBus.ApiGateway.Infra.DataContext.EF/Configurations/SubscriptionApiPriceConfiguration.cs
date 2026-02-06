using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using System;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    public class SubscriptionApiPriceConfiguration : IEntityTypeConfiguration<SubscriptionApiPrice>
    {
        public void Configure(EntityTypeBuilder<SubscriptionApiPrice> builder)
        {
            builder
                .HasIndex(a => new { a.SubscriptionApiId, a.FromDate })
                  .HasDatabaseName("IX_SubscriptionApiId&FromDate").IsUnique();

            builder.Property(p => p.CreatedAt).HasColumnType("datetime").HasDefaultValueSql("getdate()").IsRequired();
            builder.Property(p => p.UpdatedAt).HasColumnType("datetime").HasDefaultValueSql("getdate()").IsRequired();
            builder.Property(p => p.FromDate).HasColumnType("datetime").IsRequired();
            builder.Property(p => p.CreatedBy).HasDefaultValue("0").IsRequired();
            builder.Property(p => p.UpdatedBy).HasDefaultValue("0").IsRequired();
            builder.Property(p => p.Version).HasDefaultValue("0").IsRequired();
        }
    }
}
