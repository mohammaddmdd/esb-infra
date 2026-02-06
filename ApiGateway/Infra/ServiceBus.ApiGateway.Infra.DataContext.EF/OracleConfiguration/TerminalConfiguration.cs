using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using System;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{
    internal class TerminalConfiguration : IEntityTypeConfiguration<Terminal>
    {
        public void Configure(EntityTypeBuilder<Terminal> builder)
        {
            builder.ToTable("TERMINALS");

            builder.HasKey(p => p.Id).HasName("PK_dbo.Terminals");
            builder.Property(p => p.Id).HasColumnType("VARCHAR2").HasMaxLength(40).HasConversion(v => v.ToString().ToUpper(), v => Guid.Parse(v.ToUpper()));
            builder.Property(p => p.TermId).IsRequired();
            builder.Property(p => p.MerchId).IsRequired();
            builder.Property(p => p.PublicKey).HasColumnType("NCLOB");
            builder.Property(p => p.Exponent).HasColumnType("VARCHAR2").HasMaxLength(1024);
            builder.Property(p => p.DepositNumber).HasColumnType("VARCHAR2").HasMaxLength(200);
            builder.Property(p => p.AllowedMultiPayment).HasDefaultValue(false);
            builder.Property(p => p.TwoStep).HasDefaultValue(false);
            builder.Property(p => p.Timeout).HasDefaultValue(0);
            builder.Property(p => p.AllowedBillPayment).HasDefaultValue(false);
            builder.Property(p => p.TerminalType).HasDefaultValueSql("59");
            builder.Property(p => p.WebSiteUrl).HasColumnType("NCLOB").IsUnicode(); 
            builder.Property(p => p.SmallLogo).HasColumnType("NCLOB").IsUnicode(); 
            builder.Property(p => p.LargeLogo).HasColumnType("NCLOB").IsUnicode(); 
            builder.Property(p => p.AllowedShaparakPayment).HasDefaultValue(false);
            builder.Property(p => p.CheckDomain).HasDefaultValue(false);
            builder.Property(p => p.MultiPaymentTransferType).HasDefaultValueSql("0");
            builder.Property(p => p.ValidAccountList).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.BankCommission).HasColumnType("Number(18,2)").HasDefaultValueSql<decimal>("0");
            builder.Property(p => p.AllowedSettlementDays).HasDefaultValueSql("2");
            builder.Property(p => p.AllowedOcp).HasDefaultValue(false);
            builder.Property(p => p.ReceiptCountDownTime).HasDefaultValueSql("20");
            builder.Property(p => p.Enabled).HasDefaultValue(true);
            builder.Property(p => p.AllowedToPostMerchantName).HasDefaultValue(true);
            builder.Property(p => p.EnableTransactionInCutOff).HasDefaultValue(false);
            

            builder.HasIndex(i => i.TermId).HasDatabaseName("IX_Terminal_TermId");
            builder.HasIndex(i => i.MerchId).HasDatabaseName("IX_Terminal_MerchId");
            builder.HasIndex(i => new { i.TermId, i.MerchId }).HasDatabaseName("IX_Terminal_TermIdMerchId");
            builder.HasIndex(i => new { i.TermId, i.MerchId, i.Enabled }).HasDatabaseName("IX_Terminal_TermIdMerchIdEnabled");
        }
    }
}
