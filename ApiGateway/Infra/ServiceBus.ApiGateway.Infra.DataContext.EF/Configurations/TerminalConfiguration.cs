using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    public class TerminalConfiguration : IEntityTypeConfiguration<Terminal>
    {
        public void Configure(EntityTypeBuilder<Terminal> builder)
        {
            builder.HasKey(p => p.Id);
            builder.Property(p=>p.TermId).IsRequired();
            builder.Property(p=>p.MerchId).IsRequired();
            builder.Property(p=>p.PublicKey).HasMaxLength(4000);
            builder.Property(p => p.Exponent).HasMaxLength(1024);
            builder.Property(p=>p.DepositNumber).HasMaxLength(200);
            builder.Property(p=>p.AllowedMultiPayment).HasDefaultValue(false);
            builder.Property(p=>p.TwoStep).HasDefaultValue(false);
            builder.Property(p=>p.Timeout).HasDefaultValue(0);
            builder.Property(p=>p.AllowedBillPayment).HasDefaultValue(false);
            builder.Property(p=>p.TerminalType).HasDefaultValue(59);
            builder.Property(p=>p.WebSiteUrl).HasMaxLength(4000);
            builder.Property(p=>p.SmallLogo).HasMaxLength(4000);
            builder.Property(p=>p.LargeLogo).HasMaxLength(4000);
            builder.Property(p => p.AllowedShaparakPayment).HasDefaultValue(false);
            builder.Property(p => p.CheckDomain).HasDefaultValue(false);
            builder.Property(p => p.MultiPaymentTransferType).HasDefaultValue(0);
            builder.Property(p => p.ValidAccountList).HasMaxLength(4000);
            builder.Property(p => p.BankCommission).HasDefaultValue(0.00);
            builder.Property(p => p.AllowedSettlementDays).HasDefaultValue(0);
            builder.Property(p => p.AllowedOcp).HasDefaultValue(false);
            builder.Property(p => p.ReceiptCountDownTime).HasDefaultValue(20); 
            builder.Property(p => p.Enabled).HasDefaultValue(true);
            builder.Property(p => p.AllowedToPostMerchantName).HasDefaultValue(true);
            builder.Property(p => p.EnableTransactionInCutOff).HasDefaultValue(false);            

            builder.HasIndex(i => i.TermId).HasDatabaseName("IX_Terminal_TermId");
            builder.HasIndex(i => i.MerchId).HasDatabaseName("IX_Terminal_MerchId");
            builder.HasIndex(i => new { i.TermId, i.MerchId }).HasDatabaseName("IX_Terminal_TermIdMerchId");
            builder.HasIndex(i => new { i.TermId, i.MerchId,i.Enabled }).HasDatabaseName("IX_Terminal_TermIdMerchIdEnabled");
        }
    }
}

