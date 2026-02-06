using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using System;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{
    public class EventBusTopicConfiguration : IEntityTypeConfiguration<EventBusTopic>
    {
        public void Configure(EntityTypeBuilder<EventBusTopic> builder)
        {
            builder.Property(p => p.Name).HasColumnType("VARCHAR2").HasMaxLength(250).IsRequired().IsUnicode();
            builder.Property(p => p.Address).HasColumnType("VARCHAR2").HasMaxLength(800).IsRequired().IsUnicode();
            builder.Property(p => p.UserName).HasColumnType("VARCHAR2").HasMaxLength(500).IsRequired().IsUnicode();
            builder.Property(p => p.Password).HasColumnType("NVARCHAR2").HasMaxLength(2000).IsRequired().IsUnicode();
            builder.Property(p => p.LastModifyDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.Id).HasColumnType("VARCHAR2").HasMaxLength(40).HasConversion(v => v.ToString().ToUpper(), v => Guid.Parse(v.ToUpper()));
        }
    }
}
