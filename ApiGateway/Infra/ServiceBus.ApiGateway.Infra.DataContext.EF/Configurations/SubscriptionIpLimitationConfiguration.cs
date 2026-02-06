using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    class SubscriptionIpLimitationConfiguration : IEntityTypeConfiguration<SubscriptionIpLimitation>
    {
        public void Configure(EntityTypeBuilder<SubscriptionIpLimitation> builder)
        {
            builder.Property(p => p.FromIpAddress).HasColumnType("varchar(50)").IsRequired();
            builder.Property(p => p.ToIpAddress).HasColumnType("varchar(50)").IsRequired();
            builder.Property(p => p.CreatedAt).HasColumnType("datetime").HasDefaultValueSql("getdate()").IsRequired();
            builder.Property(p => p.UpdatedAt).HasColumnType("datetime").HasDefaultValueSql("getdate()").IsRequired();
            builder.Property(p => p.CreatedBy).HasDefaultValue("0");
            builder.Property(p => p.UpdatedBy).HasDefaultValue("0");
            builder.Property(p => p.Version).HasDefaultValue("0");
        }
    }
}
