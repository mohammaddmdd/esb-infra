using BTM.Domain.ThirdPartyPaymentTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
{
    public class ThirdPartyPaymentTransactionConfiguration : IEntityTypeConfiguration<ThirdPartyPaymentTransaction>
    {
        public void Configure(EntityTypeBuilder<ThirdPartyPaymentTransaction> builder)
        {

            #region ThirdPartyPayment

            #region Indexes

            builder
              .HasIndex(a => new { a.TransactionId })
              .HasName("IX_ThirdPartyPaymentTransaction_TransactionId");


            builder
               .HasIndex(a => new { a.IsSuccess })
               .HasName("IX_ThirdPartyPaymentTransaction_IsSuccess");


            builder
               .HasIndex(a => new { a.TransactionType })
               .HasName("IX_ThirdPartyPaymentTransaction_TransactionType");


            builder
               .HasIndex(a => new { a.RequestId })
               .HasName("IX_ThirdPartyPaymentTransaction_RequestId");


            builder
               .HasIndex(a => new { a.BaseDateTime })
               .HasName("IX_ThirdPartyPaymentTransaction_BaseDateTime");


            builder
               .HasIndex(a => new { a.TransactionDate })
               .HasName("IX_ThirdPartyPaymentTransaction_TransactionDate");


            builder
               .HasIndex(a => new { a.CreateDateTime })
               .HasName("IX_ThirdPartyPaymentTransaction_CreateDateTime");


            builder
               .HasIndex(a => new { a.InsertDate })
               .HasName("IX_ThirdPartyPaymentTransaction_InsertDate");


            builder
               .HasIndex(a => new { a.RsCode })
               .HasName("IX_ThirdPartyPaymentTransaction_RsCode");


            builder
               .HasIndex(a => new { a.ReferenceNumber })
               .HasName("IX_ThirdPartyPaymentTransaction_ReferenceNumber");


            builder
               .HasIndex(a => new { a.SeqNumber })
               .HasName("IX_ThirdPartyPaymentTransaction_SeqNumber");


            #endregion

            builder.Property(p => p.TransactionId).HasMaxLength(450);
            builder.Property(p => p.Message).HasMaxLength(4000);
            builder.Property(p => p.RequestId).HasMaxLength(500);
            builder.Property(p => p.HashCardNumber).HasMaxLength(4000);
            builder.Property(p => p.EncryptCardNumber).HasMaxLength(4000);
            builder.Property(p => p.MaskCardNumber).HasMaxLength(30);
            builder.Property(p => p.Email).HasMaxLength(400);
            builder.Property(p => p.ClientIP).HasMaxLength(50);
            builder.Property(p => p.Terminal).HasMaxLength(100);
            builder.Property(p => p.CardHolderMobileNo).HasMaxLength(100);
            builder.Property(p => p.AppName).HasMaxLength(1000);
            builder.Property(p => p.CompanyName).HasMaxLength(100);
            builder.Property(p => p.SeqNumber).HasMaxLength(100);
            builder.Property(p => p.ReferenceNumber).HasMaxLength(100);
            builder.Property(p => p.ErrorCode).HasMaxLength(4000);
            builder.Property(p => p.TransactionDate);
            builder.Property(p => p.EndPointAddress).HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasMaxLength(25);


            #endregion
        }
    }
}
