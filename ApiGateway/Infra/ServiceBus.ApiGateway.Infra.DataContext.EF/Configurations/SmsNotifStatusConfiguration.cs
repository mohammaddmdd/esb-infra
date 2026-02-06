using ServiceBus.ApiGateway.Core.Business.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    public class SmsNotifStatusConfiguration : IEntityTypeConfiguration<SmsNotifStatus>
    {
        public void Configure(EntityTypeBuilder<SmsNotifStatus> builder)
        {
            builder.Property(a => a.MobileNumber).HasMaxLength(20).IsRequired();
            builder.HasIndex(m => m.MobileNumber).IsUnique(true);
            builder.Property(a => a.ClientId).IsRequired();
            builder.HasIndex(m => m.ClientId).IsUnique(false);
            builder.Property(a => a.Zone).HasMaxLength(50).IsRequired();
            builder.Property(a => a.RequestId).HasMaxLength(500).IsRequired();
            builder.HasIndex(m => m.Zone).IsUnique(false);
            builder.HasIndex(m => m.RequestId).IsUnique(false);
            builder.Property(p => p.InsertDate).HasColumnType("datetime").HasDefaultValueSql("getdate()").IsRequired();
            builder.Property(p => p.UpdateDate).HasColumnType("datetime").HasDefaultValueSql("getdate()").IsRequired();
        }
    }
}
