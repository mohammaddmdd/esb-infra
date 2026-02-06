using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using System;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{
    public class StaticValueConfiguration : IEntityTypeConfiguration<StaticValue>
    {
        public void Configure(EntityTypeBuilder<StaticValue> builder)
        {
            builder.HasKey(p => p.Id).HasName("PK_dbo.StaticValues");
            builder.Property(p => p.Id).HasColumnType("VARCHAR2").HasMaxLength(40).HasConversion(v => v.ToString().ToUpper(), v => Guid.Parse(v.ToUpper()));
            builder.Property(p => p.Name).HasColumnType("VARCHAR2").HasMaxLength(100).IsRequired().IsUnicode();
            builder.Property(p => p.Description).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.Value).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.ClientId);
            builder.Property(p => p.ModuleId);
            builder.Property(p => p.ModuleApiId);
            builder.Property(p => p.SubscriptionId);
        }
    }
}
