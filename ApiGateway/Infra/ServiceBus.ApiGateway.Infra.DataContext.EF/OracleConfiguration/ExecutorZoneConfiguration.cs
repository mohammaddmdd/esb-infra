using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{
    public class ExecutorZoneConfiguration : IEntityTypeConfiguration<ExecutorZone>
    {
        public void Configure(EntityTypeBuilder<ExecutorZone> builder)
        {
            builder.HasIndex(a => a.QueueName);
            builder.HasKey(p => p.Id).HasName("PK_dbo.ExecutorZones");
            builder.Property(p => p.QueueName).HasColumnType("VARCHAR2").HasMaxLength(50).IsRequired().IsUnicode();
        }
    }
}
