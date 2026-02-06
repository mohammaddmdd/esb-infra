using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using System;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    class ModuleApiStepDataMappingConfiguration : IEntityTypeConfiguration<ModuleApiStepDataMapping>
    {
        public void Configure(EntityTypeBuilder<ModuleApiStepDataMapping> builder)
        {
           builder.Property(p => p.Id).HasDefaultValueSql("NEWSEQUENTIALID()");
            builder.Property(p => p.MappingArea).HasMaxLength(100).IsRequired();
            builder.Property(p => p.ContentType).HasMaxLength(100).IsRequired();
            builder.Property(p => p.CreatedAt).HasColumnType("datetime").IsRequired().HasDefaultValueSql("GETDATE()");
            builder.Property(p => p.UpdatedAt).HasColumnType("datetime").IsRequired().HasDefaultValueSql("GETDATE()");
            builder.Property(p => p.CreatedBy).IsRequired().HasDefaultValueSql("0");
            builder.Property(p => p.UpdatedBy).IsRequired().HasDefaultValueSql("0");
            builder.Property(p => p.Version).IsRequired().HasDefaultValueSql("1");
            builder.Property(p => p.HttpStatusCode).HasMaxLength(20);
            builder.Property(p => p.MergeContent).HasDefaultValue(false);
            builder.HasOne(p => p.ModuleApiStep).WithOne(p => p.ModuleApiStepDataMapping);


        }
    }
}
