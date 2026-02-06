using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{
    class SubscriptionIpLimitationConfiguration : IEntityTypeConfiguration<SubscriptionIpLimitation>
    {
        public void Configure(EntityTypeBuilder<SubscriptionIpLimitation> builder)
        {
            builder.Property(p => p.FromIpAddress).HasColumnType("varchar2").HasMaxLength(50).IsRequired();
            builder.Property(p => p.ToIpAddress).HasColumnType("varchar2").HasMaxLength(50).IsRequired();
            builder.Property(p => p.CreatedAt).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired().HasDefaultValueSql("LOCALTIMESTAMP");
            builder.Property(p => p.UpdatedAt).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired().HasDefaultValueSql("LOCALTIMESTAMP");
            builder.Property(p => p.CreatedBy).HasDefaultValue("0");
            builder.Property(p => p.UpdatedBy).HasDefaultValue("0");
            builder.Property(p => p.Version).HasDefaultValue("0");
        }
    }
}
