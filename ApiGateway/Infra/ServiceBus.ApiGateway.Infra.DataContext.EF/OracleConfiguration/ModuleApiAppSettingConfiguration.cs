using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using System;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{
    public class ModuleApiAppSettingConfiguration : IEntityTypeConfiguration<ModuleApiAppSetting>
    {
        public void Configure(EntityTypeBuilder<ModuleApiAppSetting> builder)
        {
            builder.HasKey(e => new { e.AppSettingId, e.ModuleApiId }).HasName("PK_dbo.ModuleApiAppSettings");
            builder.Property(p => p.AppSettingId).HasColumnType("VARCHAR2").HasMaxLength(40).HasConversion(v => v.ToString().ToUpper(), v => Guid.Parse(v.ToUpper()));

            //builder.HasMany(s => s.ModuleApiInputTypes)
            //    .WithOne(c => c.Bank).OnDelete(DeleteBehavior.NoAction);
        }
    }
}
