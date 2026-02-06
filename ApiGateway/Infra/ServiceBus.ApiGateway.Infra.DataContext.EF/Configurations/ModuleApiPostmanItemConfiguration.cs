using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using System;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    public class ModuleApiPostmanItemConfiguration : IEntityTypeConfiguration<ModuleApiPostmanItem>
    {
        public void Configure(EntityTypeBuilder<ModuleApiPostmanItem> builder)
        {
            builder.Property(a => a.Title).HasMaxLength(200).IsRequired();
            builder.Property(p => p.UpdatedAt).HasColumnType("datetime").HasDefaultValueSql("getdate()").IsRequired();
            builder.Property(p => p.UpdatedBy).HasDefaultValue("0");
            builder.Property(p => p.ItemBody).HasColumnType("nvarchar(max)");
            builder.Property(p => p.Description).HasMaxLength(400);

        }
    }
}
