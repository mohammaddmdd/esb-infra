using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{
    public class AppSettingConfiguration : IEntityTypeConfiguration<AppSetting>
    {
        public void Configure(EntityTypeBuilder<AppSetting> builder)
        {
            builder.HasKey(p => p.Id).HasName("PK_dbo.AppSettings");
            builder.HasIndex(a => a.Key).HasDatabaseName("IX_AppSetting_Key").IsUnique(true);
            builder.Property(p => p.Key).HasColumnType("VARCHAR2").HasMaxLength(100).IsRequired().IsUnicode();
            builder.Property(p => p.Value).HasColumnType("CLOB").IsUnicode();
            builder.Property(p => p.Group).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.Description).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.IsEncrypted).IsRequired();
            builder.Property(p => p.ConfigType).HasDefaultValue<ConfigType>(ConfigType.Operation);
            builder.Property(p => p.Id).HasColumnType("VARCHAR2").HasMaxLength(40).HasConversion(v => v.ToString().ToUpper(), v => Guid.Parse(v.ToUpper()));

            builder.HasMany(s => s.ModuleApiAppSettings)
                .WithOne(c => c.AppSetting).OnDelete(DeleteBehavior.NoAction);
        }
    }
}
