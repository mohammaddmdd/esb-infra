using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using System;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{
    public class BankBinConfiguration : IEntityTypeConfiguration<BankBin>
    {
        public void Configure(EntityTypeBuilder<BankBin> builder)
        {
            builder.Property(a => a.Bin).IsRequired();
            builder.HasIndex(m => m.Bin).HasDatabaseName("IX_BankBin_Bin").IsUnique(true);
            builder.Property(a => a.FaName).HasColumnType("VARCHAR2").HasMaxLength(100).IsRequired().IsUnicode();
            builder.Property(a => a.EnName).HasColumnType("VARCHAR2").HasMaxLength(100).IsRequired().IsUnicode();
            builder.Property(p => p.Id).HasColumnType("VARCHAR2").HasMaxLength(40).HasConversion(v => v.ToString().ToUpper(), v => Guid.Parse(v.ToUpper()));
        }
    }
}
