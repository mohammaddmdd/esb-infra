using BTM.Domain.BillPaymentTransaction;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
{
    public class BillPaymentTransactionConfiguration : IEntityTypeConfiguration<BillPaymentTransaction>
    {
        public void Configure(EntityTypeBuilder<BillPaymentTransaction> builder)
        {

            #region BillPayment

            builder
               .HasIndex(a => new { a.TransactionId })
               .HasName("IX_BillPaymentTransaction_TransactionId");

            builder
               .HasIndex(a => new { a.IsSuccess })
               .HasName("IX_BillPaymentTransaction_IsSuccess");

            builder
               .HasIndex(a => new { a.CreateDateTime })
               .HasName("IX_BillPaymentTransaction_CreateDateTime");

            builder
               .HasIndex(a => new { a.InsertDate })
               .HasName("IX_BillPaymentTransaction_InsertDate");

            builder
               .HasIndex(a => new { a.RequestId })
               .HasName("IX_BillPaymentTransaction_RequestId");

            builder
               .HasIndex(a => new { a.BaseDateTime })
               .HasName("IX_BillPaymentTransaction_BaseDateTime");

            builder
               .HasIndex(a => new { a.TransDate })
               .HasName("IX_BillPaymentTransaction_TransDate");

            builder
               .HasIndex(a => new { a.SeqNumber })
               .HasName("IX_BillPaymentTransaction_SeqNumber");

            builder
               .HasIndex(a => new { a.ReferenceNumber })
               .HasName("IX_BillPaymentTransaction_ReferenceNumber");

            builder
               .HasIndex(a => new { a.TransactionType })
               .HasName("IX_BillPaymentTransaction_TransactionType");

            builder
               .HasIndex(a => new { a.RsCode })
               .HasName("IX_BillPaymentTransaction_RsCode");

            builder
               .HasIndex(a => new { a.DestCommandID })
               .HasName("IX_BillPaymentTransaction_DestCommandID");

            builder
               .HasIndex(a => new { a.TransactionDate })
               .HasName("IX_BillPaymentTransaction_TransactionDate");

            builder.Property(p => p.TransactionId).HasMaxLength(450);
            builder.Property(p => p.Message).HasMaxLength(4000);
            builder.Property(p => p.RequestId).HasMaxLength(500);
            builder.Property(p => p.HashCardNumber).HasMaxLength(4000);
            builder.Property(p => p.EncryptCardNumber).HasMaxLength(4000);
            builder.Property(p => p.MaskCardNumber).HasMaxLength(30);
            builder.Property(p => p.Email).HasMaxLength(400);
            builder.Property(p => p.ClientIP).HasMaxLength(50);
            builder.Property(p => p.BillIdentificationArg).HasMaxLength(500);
            builder.Property(p => p.PaymentIdentificationArg).HasMaxLength(500);
            builder.Property(p => p.Terminal).HasMaxLength(100);
            builder.Property(p => p.Mobile).HasMaxLength(50);
            builder.Property(p => p.SeqNumber).HasMaxLength(100);
            builder.Property(p => p.ReferenceNumber).HasMaxLength(100);
            builder.Property(p => p.ErrorCode).HasMaxLength(4000);
            builder.Property(p => p.TransactionDate);
            builder.Property(p => p.Track2).HasMaxLength(4000);
            builder.Property(p => p.PinBlock).HasMaxLength(4000);
            builder.Property(p => p.AppName).HasMaxLength(4000);
            builder.Property(p => p.EndPointAddress).HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasMaxLength(25);

            #endregion

        }
    }
}
