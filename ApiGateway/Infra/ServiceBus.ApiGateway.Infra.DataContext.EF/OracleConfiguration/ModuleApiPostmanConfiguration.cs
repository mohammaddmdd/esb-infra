using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using System;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{
    public class ModuleApiPostmanConfiguration : IEntityTypeConfiguration<ModuleApiPostman>
    {
        public void Configure(EntityTypeBuilder<ModuleApiPostman> builder)
        {
            builder.HasMany(s => s.Items)
                .WithOne(c => c.ModuleApiPostman)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(p => p.Title).HasColumnType("VARCHAR2").HasMaxLength(200);
            builder.Property(a => a.ModuleId).IsRequired();
            builder.Property(a => a.ModuleApiId).IsRequired();
            builder.Property(p => p.UpdatedBy).HasDefaultValue("0");
            builder.Property(p => p.CreatedBy).HasDefaultValue("0");
            builder.Property(p => p.UpdatedAt).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.CreatedAt).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
        }
    }
}
