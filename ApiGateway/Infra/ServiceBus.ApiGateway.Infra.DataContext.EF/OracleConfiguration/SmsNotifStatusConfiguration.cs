using ServiceBus.ApiGateway.Core.Business.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{
    public class SmsNotifStatusConfiguration : IEntityTypeConfiguration<SmsNotifStatus>
    {
        public void Configure(EntityTypeBuilder<SmsNotifStatus> builder)
        {
            builder.Property(a => a.MobileNumber).HasColumnType("VARCHAR2").HasMaxLength(20).IsRequired();
            builder.HasIndex(m => m.MobileNumber).IsUnique(true);
            builder.Property(a => a.ClientId).IsRequired();
            builder.HasIndex(m => m.ClientId).IsUnique(false);
            builder.Property(a => a.Zone).HasColumnType("VARCHAR2").HasMaxLength(50).IsRequired();
            builder.Property(a => a.RequestId).HasColumnType("VARCHAR2").HasMaxLength(500).IsRequired();
            builder.HasIndex(m => m.Zone).IsUnique(false);
            builder.HasIndex(m => m.RequestId).IsUnique(false);
            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.UpdateDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.Id).HasColumnType("VARCHAR2").HasMaxLength(40).HasConversion(v => v.ToString().ToUpper(), v => Guid.Parse(v.ToUpper()));
        }
    }
}
