using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using System;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{
    class ModuleApiStepPropMappingConfiguration : IEntityTypeConfiguration<ModuleApiStepPropMapping>
    {
        public void Configure(EntityTypeBuilder<ModuleApiStepPropMapping> builder)
        {
            builder.Property(p => p.ContentType).HasColumnType("VARCHAR2").HasMaxLength(100);
            builder.Property(p => p.PropValuePaths).HasColumnType("VARCHAR2").HasMaxLength(500).IsRequired();
            builder.Property(p => p.CreatedAt).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired().HasDefaultValueSql("LOCALTIMESTAMP");
            builder.Property(p => p.UpdatedAt).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired().HasDefaultValueSql("LOCALTIMESTAMP");
            builder.Property(p => p.PropName).HasColumnType("VARCHAR2").HasMaxLength(250).IsRequired();
            builder.Property(p => p.ValuePlace).HasColumnType("VARCHAR2").HasMaxLength(50).IsRequired();
            builder.HasOne(p => p.ModuleApiStep).WithMany(p => p.ModuleApiStepPropMappings);
            builder.Property(p => p.CreatedBy).IsRequired().HasDefaultValueSql("0");
            builder.Property(p => p.UpdatedBy).IsRequired().HasDefaultValueSql("0");
            builder.Property(p => p.Version).IsRequired().HasDefaultValueSql("1");
            builder.Property(p => p.Id).HasColumnType("VARCHAR2").HasMaxLength(40).HasConversion(v => v.ToString().ToUpper(), v => Guid.Parse(v.ToUpper()));
        }
    }
}
