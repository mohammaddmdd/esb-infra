using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using System;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{
    class HeaderConfiguration : IEntityTypeConfiguration<Header>
    {
        public void Configure(EntityTypeBuilder<Header> builder)
        {
            builder.ToTable("HEADERS");
            builder.Property(p => p.OutgoingName).HasColumnType("VARCHAR2").HasMaxLength(2000);
            builder.Property(p => p.CreatedAt).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired().HasDefaultValueSql("LOCALTIMESTAMP");
            builder.Property(p => p.UpdatedAt).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired().HasDefaultValueSql("LOCALTIMESTAMP");
            builder.Property(p => p.CreatedBy).HasDefaultValueSql("0");
            builder.Property(p => p.UpdatedBy).HasDefaultValueSql("0");
            builder.Property(p => p.Version).HasDefaultValueSql("0");
            builder.HasIndex(p => p.ModuleId).HasDatabaseName("IX_ModuleId");
            builder.HasIndex(p => p.ModuleApiId).HasDatabaseName("IX_ModuleApiId");
            builder.HasIndex(p => p.ModuleApiStepId).HasDatabaseName("IX_ModuleApiStepId");
            builder.Property(p => p.IsActive).HasDefaultValue<bool>(true).IsRequired();
            builder.Property(p => p.ModuleApiStepId).HasColumnType("VARCHAR2").HasMaxLength(40).HasConversion(v => v.ToString().ToUpper(), v => Guid.Parse(v.ToUpper()));
        }
    }
}