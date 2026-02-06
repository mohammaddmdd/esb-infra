using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using System;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{
    public class ReferenceNumberSettingConfiguration : IEntityTypeConfiguration<ReferenceNumberSetting>
    {
        public void Configure(EntityTypeBuilder<ReferenceNumberSetting> builder)
        {
            builder.HasKey(p => p.Id).HasName("PK_dbo.ReferenceNumberSettings");
            builder.Property(p => p.Id).HasColumnType("VARCHAR2").HasMaxLength(40).HasConversion(v => v.ToString().ToUpper(), v => Guid.Parse(v.ToUpper()));
            builder.Property(p => p.LastUpdate).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.Name).HasColumnType("VARCHAR2").IsUnicode().HasMaxLength(200).IsRequired();
            builder.Property(p => p.Description).HasColumnType("VARCHAR2").HasMaxLength(2000);
            builder.HasIndex(h => h.Name).HasDatabaseName("IX_ReferenceNumberSetting_Name").IsUnique(true).IsClustered(false);
            builder.HasIndex(h => h.IsActive).HasDatabaseName("IX_IsActive").IsClustered(false);
        }
    }
}