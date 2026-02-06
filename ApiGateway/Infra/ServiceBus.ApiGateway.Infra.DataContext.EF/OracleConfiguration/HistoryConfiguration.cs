using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using System;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{
    public class HistoryConfiguration : IEntityTypeConfiguration<History>
    {
        public void Configure(EntityTypeBuilder<History> builder)
        {
            builder.HasKey(p => p.Id).HasName("PK_dbo.Histories");
            builder.Property(p => p.Id).HasColumnType("VARCHAR2").HasMaxLength(40).HasConversion(v => v.ToString().ToUpper(), v => Guid.Parse(v.ToUpper()));
            builder.Property(p => p.Date).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.EntityType).HasColumnType("VARCHAR2").HasMaxLength(500);
            builder.Property(p => p.Action).HasColumnType("VARCHAR2").HasMaxLength(100);
            builder.Property(p => p.ReferenceId).HasColumnType("NCLOB");
            builder.Property(p => p.NewData).HasColumnType("NCLOB");
            builder.Property(p => p.OldData).HasColumnType("NCLOB");
            builder.Property(p => p.EntityId).HasColumnType("VARCHAR2").HasMaxLength(100);
            builder.Property(p => p.AuditDetail).HasColumnType("VARCHAR2").HasMaxLength(1000);

            builder.HasIndex(p => p.EntityType);
            builder.HasIndex(p => p.UserId);
            builder.HasIndex(p => p.Date);
		}
    }
}
