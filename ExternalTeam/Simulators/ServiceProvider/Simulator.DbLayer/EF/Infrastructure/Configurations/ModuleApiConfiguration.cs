using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Newtonsoft.Json;
using Simulator.Shared.Models;
using Simulator.Shared.Models.EntityModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Simulator.DbLayer.EF.Infrastructure.Configurations
{
    public class ModuleApiConfiguration : IEntityTypeConfiguration<ModuleApi>
    {
        public void Configure(EntityTypeBuilder<ModuleApi> builder)
        {
            builder.ToTable("ModuleApi");
            builder.HasIndex(a => a.Path);
            builder.HasIndex(a => a.UniqueIdentifier);
            builder.HasIndex(a => a.ContentType);
            builder.HasIndex(a => a.HttpMethod);
            builder.HasIndex(a => a.SoapAction);

            builder.Property(m => m.Name).HasMaxLength(4000).IsRequired();
            //builder.HasIndex(a => new { a.Name, a.ModuleId }).IsUnique();
            builder.Property(m => m.Description).HasMaxLength(4000);
            //builder.HasIndex(a => new { a.Path, a.UniqueIdentifier, a.HttpMethod, a.ContentType }).IsUnique();
            builder.Property(m => m.Path).HasMaxLength(4000);
            builder.Property(m => m.ContentType).HasMaxLength(100).IsRequired();
            builder.Property(m => m.SoapAction).HasMaxLength(500);
            builder.Property(m => m.UniqueIdentifier).HasMaxLength(450);
            builder.Property(a => a.State).HasConversion<string>().HasMaxLength(50);
            builder.Property(a => a.HttpMethod).HasConversion<string>().HasMaxLength(50).IsRequired();
            builder.Property(a => a.ExecuteMode).HasConversion<string>().HasMaxLength(50);
            builder.Property(m => m.UserId);
            builder.Property(m => m.AreaId);
            builder.HasMany(m => m.Scenarios).WithOne(s => s.ScenarioModuleApi).HasForeignKey(a => a.ModuleApiId).IsRequired().OnDelete(DeleteBehavior.ClientNoAction);
        }
    }
}