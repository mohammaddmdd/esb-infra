 
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApplication1.Entities;

namespace WebApplication1.Contexts.OracleConfiguration
{
    public class PayaPaymentOrderConfiguration : IEntityTypeConfiguration<PayaPaymentOrder>
    {
        public void Configure(EntityTypeBuilder<PayaPaymentOrder> builder)
        {
            #region PayaPaymentOrder

           builder.ToTable("PAYAPAYMENTORDER");
           builder
                .HasIndex(a => new { a.FileName })
                .HasDatabaseName("IX_PayaPaymentOrder_FileName");

           builder.HasKey(p => p.FileName).HasName("PK_FileName");
           builder.Property(p => p.FileName).HasMaxLength(250).IsUnicode();
           builder.Property(p => p.RequestId).HasMaxLength(500).IsUnicode();
           builder.Property(p => p.MessageIdentification).HasMaxLength(200).IsUnicode();
           builder.Property(p => p.CreationDateTime).HasMaxLength(50).IsUnicode(); 
           builder.Property(p => p.NumberOfTransactions).HasMaxLength(50).IsUnicode(); 
           builder.Property(p => p.TotalInterBankSettlementCcy).HasMaxLength(20).IsUnicode(); 
           builder.Property(p => p.TotalInterBankSettlementText).HasMaxLength(50).IsUnicode(); 
           builder.Property(p => p.InterBankSettlementDate).HasMaxLength(50).IsUnicode(); 
           builder.Property(p => p.SettlementMethod).HasMaxLength(10).IsUnicode(); // const 
           builder.Property(p => p.PaymentTypeServiceLevel).HasMaxLength(10).IsUnicode(); // const 

            #endregion

        }
    }
}
