using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{
    public class InfraAppSettingValueConfiguration : IEntityTypeConfiguration<InfraAppSettingValue>
    {
        public void Configure(EntityTypeBuilder<InfraAppSettingValue> builder)
        {
            builder.HasKey(p => p.Id).HasName("PK_dbo.InfraAppSettingValues");
			builder.Property(p => p.Value).HasColumnType("NCLOB");
            builder.Property(p => p.Id).HasColumnType("VARCHAR2").HasMaxLength(40).HasConversion(v => v.ToString().ToUpper(), v => Guid.Parse(v.ToUpper()));
			builder.Property(p => p.Bank_Name).HasColumnType("VARCHAR2").HasMaxLength(200).IsRequired();
            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.Node_Key).HasColumnType("VARCHAR2").HasMaxLength(200);
            builder.Property(p => p.IsEnabled).ValueGeneratedNever().HasDefaultValue<bool>(true).IsRequired();

            builder.HasIndex(m => new { m.InfraAppSettingId, m.Bank_Name, m.Node_Key })
                .HasDatabaseName("IX_InfraAppSettingId_BankName_NodeKey").IsUnique();
        }
    }
}
