using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using System;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{
    public class ModuleApiPostmanItemConfiguration : IEntityTypeConfiguration<ModuleApiPostmanItem>
    {
        public void Configure(EntityTypeBuilder<ModuleApiPostmanItem> builder)
        {
            builder.Property(p => p.Title).HasColumnType("VARCHAR2").HasMaxLength(200).IsRequired();
            builder.Property(p => p.ItemBody).HasColumnType("NCLOB");
            builder.Property(p => p.Description).HasColumnType("VARCHAR2").HasMaxLength(400);
            builder.Property(p => p.UpdatedBy).HasDefaultValue("0");
            builder.Property(p => p.CreatedBy).HasDefaultValue("0");
            builder.Property(p => p.UpdatedAt).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.CreatedAt).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();

        }
    }
}
