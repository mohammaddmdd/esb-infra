using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using System;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    public class ModuleApiPostmanConfiguration : IEntityTypeConfiguration<ModuleApiPostman>
    {
        public void Configure(EntityTypeBuilder<ModuleApiPostman> builder)
        {
            builder.HasMany(s => s.Items)
                .WithOne(c => c.ModuleApiPostman)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(a => a.Title).HasMaxLength(200).IsRequired();
            builder.Property(a => a.ModuleId).IsRequired();
            builder.Property(a => a.ModuleApiId).IsRequired();
        }
    }
}
