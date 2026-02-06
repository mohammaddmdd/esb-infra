using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using System;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    class ModuleApiStepPropMappingConfiguration : IEntityTypeConfiguration<ModuleApiStepPropMapping>
    {
        public void Configure(EntityTypeBuilder<ModuleApiStepPropMapping> builder)
        {
            builder.Property(p => p.Id).HasDefaultValueSql("NEWSEQUENTIALID()");
            builder.Property(p => p.ContentType).HasMaxLength(100);
            builder.Property(p => p.PropValuePaths).HasMaxLength(500).IsRequired();
            builder.Property(p => p.CreatedAt).HasColumnType("datetime").IsRequired().HasDefaultValueSql("GETDATE()");
            builder.Property(p => p.UpdatedAt).HasColumnType("datetime").IsRequired().HasDefaultValueSql("GETDATE()");
            builder.Property(p => p.PropName).HasMaxLength(250).IsRequired();
            builder.Property(p => p.ValuePlace).HasMaxLength(50).IsRequired();
            builder.HasOne(p => p.ModuleApiStep).WithMany(p => p.ModuleApiStepPropMappings);
            builder.Property(p => p.CreatedBy).IsRequired().HasDefaultValueSql("0");
            builder.Property(p => p.UpdatedBy).IsRequired().HasDefaultValueSql("0");
            builder.Property(p => p.Version).IsRequired().HasDefaultValueSql("1");

        }
    }
}
