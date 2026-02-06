using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using System;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{
    class ModuleApiStepDataMappingConfiguration : IEntityTypeConfiguration<ModuleApiStepDataMapping>
    {
        public void Configure(EntityTypeBuilder<ModuleApiStepDataMapping> builder)
        {
            builder.Property(p => p.MappingArea).HasColumnType("VARCHAR2").HasMaxLength(100).IsRequired();
            builder.Property(p => p.ContentType).HasColumnType("VARCHAR2").HasMaxLength(100).IsRequired();
            builder.Property(p => p.CreatedAt).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired().HasDefaultValueSql("LOCALTIMESTAMP");
            builder.Property(p => p.UpdatedAt).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired().HasDefaultValueSql("LOCALTIMESTAMP");
            builder.Property(p => p.HttpStatusCode).HasMaxLength(20);
            builder.HasOne(p => p.ModuleApiStep).WithOne(p => p.ModuleApiStepDataMapping);
            builder.Property(p => p.CreatedBy).IsRequired().HasDefaultValueSql("0");
            builder.Property(p => p.UpdatedBy).IsRequired().HasDefaultValueSql("0");
            builder.Property(p => p.Version).IsRequired().HasDefaultValueSql("1");
            builder.Property(p => p.Id).HasColumnType("VARCHAR2").HasMaxLength(40).HasConversion(v => v.ToString().ToUpper(), v => Guid.Parse(v.ToUpper()));
            builder.Property(p => p.ModuleApiStepId).HasColumnType("VARCHAR2").HasMaxLength(40).HasConversion(v => v.ToString().ToUpper(), v => Guid.Parse(v.ToUpper()));
            builder.Property(p => p.Headers).HasColumnType("NCLOB");
            builder.Property(p => p.ContentArray).HasColumnType("NCLOB");
            builder.Property(p => p.Content).HasColumnType("NCLOB");
            builder.Property(p => p.MergeContent).HasDefaultValue(false);

        }
    }
}
