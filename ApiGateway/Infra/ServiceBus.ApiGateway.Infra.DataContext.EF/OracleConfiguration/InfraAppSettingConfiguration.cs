using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{
    public class InfraAppSettingConfiguration : IEntityTypeConfiguration<InfraAppSetting>
    {
        public void Configure(EntityTypeBuilder<InfraAppSetting> builder)
        {
            builder.HasKey(p => p.Id).HasName("PK_dbo.InfraAppSettings");
			builder.Property(p => p.Path).HasColumnType("VARCHAR2").HasMaxLength(2000).IsUnicode().IsRequired();
			builder.Property(p => p.Using_Version).IsRequired();
            builder.Property(p => p.Description).HasColumnType("VARCHAR2").HasMaxLength(2000);
            builder.Property(p => p.Default_Value).HasColumnType("NCLOB");
			builder.Property(p => p.App_Name).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode().IsRequired();
			builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6);
			builder.Property(p => p.Id).HasColumnType("VARCHAR2").HasMaxLength(40).HasConversion(v => v.ToString().ToUpper(), v => Guid.Parse(v.ToUpper()));

            builder.HasIndex(m => new { m.Path, m.App_Name, m.Using_Version })
                   .HasDatabaseName("IX_Path_AppName_UsingVersion").IsUnique();

            builder.HasMany(s => s.InfraAppSettingValues)
                .WithOne(c => c.InfraAppSetting).OnDelete(DeleteBehavior.Cascade)
                .HasForeignKey(s => s.InfraAppSettingId);
        }
    }
}
