using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{
    public class BankVersionConfiguration : IEntityTypeConfiguration<BankVersion>
    {
        public void Configure(EntityTypeBuilder<BankVersion> builder)
        {
            builder.HasKey(p => p.Id).HasName("PK_dbo.BankVersions");
            builder.Property(p => p.Id).HasColumnType("VARCHAR2").HasMaxLength(40).HasConversion(v => v.ToString().ToUpper(), v => Guid.Parse(v.ToUpper()));
            builder.Property(p => p.Using_Version).IsRequired().IsUnicode();
            builder.Property(p => p.Description).HasColumnType("VARCHAR2").HasMaxLength(500);
            builder.Property(p => p.Bank_Name).HasColumnType("VARCHAR2").HasMaxLength(200).IsRequired().IsUnicode();
            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6);

            builder.HasIndex(m => new { m.Id, m.Using_Version, m.Bank_Name })
              .HasDatabaseName("IX_Id_UsingVersion_BankName").IsUnique();
        }
    }
}
