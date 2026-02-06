 
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApplication1.Entities;

namespace WebApplication1.Contexts.OracleConfiguration
{
    public class PayaPaymentOrderDetailsConfiguration : IEntityTypeConfiguration<PayaPaymentOrderDetails>
    {
        public void Configure(EntityTypeBuilder<PayaPaymentOrderDetails> builder)
        {
            #region PayaPaymentOrder

            builder.ToTable("PAYAPAYMENTORDERDETAILS");
            builder
                .HasIndex(a => new { a.FileName })
                .HasDatabaseName("IX_PayaPaymentOrderDetails_FileName");
            builder.Property(p => p.FileName).HasMaxLength(250).IsUnicode(); 
           builder.Property(p => p.InstructionIdentification).HasMaxLength(500).IsUnicode(); 
           builder.Property(p => p.EndToEndIdentification).HasMaxLength(100).IsUnicode(); 
           builder.Property(p => p.TransactionIdentification).HasMaxLength(100).IsUnicode(); 
           builder.Property(p => p.Ccy).HasMaxLength(10).IsUnicode();
           builder.Property(p => p.InterBankSettlementAmount).HasMaxLength(50).IsUnicode(); 
           builder.Property(p => p.ChargeBearer).HasMaxLength(10).IsUnicode(); // const 
           builder.Property(p => p.DebtorFullName).HasMaxLength(100).IsUnicode(); 
           builder.Property(p => p.DebtorAddressLine).HasMaxLength(10).IsUnicode(); 
           builder.Property(p => p.DebtorCountry).HasMaxLength(2).IsUnicode(); //const 
           builder.Property(p => p.DebtorIdentification).HasMaxLength(50).IsUnicode(); 
           builder.Property(p => p.DebtorIdType).HasMaxLength(50).IsUnicode(); 
           builder.Property(p => p.DebtorIBAN).HasMaxLength(26).IsUnicode(); 
           builder.Property(p => p.DebtorBIC).HasMaxLength(15).IsUnicode(); 
           builder.Property(p => p.CreditorBIC).HasMaxLength(15).IsUnicode(); 
           builder.Property(p => p.CreditorFullName).HasMaxLength(100).IsUnicode(); 
           builder.Property(p => p.CreditorAddressLine).HasMaxLength(10).IsUnicode(); 
           builder.Property(p => p.CreditorCountry).HasMaxLength(2).IsUnicode(); //const 
           builder.Property(p => p.CreditorIdentification).HasMaxLength(50).IsUnicode(); 
           builder.Property(p => p.CreditorIdType).HasMaxLength(50).IsUnicode(); 
           builder.Property(p => p.CreditorIBAN).HasMaxLength(26).IsUnicode(); 
           builder.Property(p => p.RemittanceInformation).HasMaxLength(200).IsUnicode(); 

            #endregion


        }
    }
}
