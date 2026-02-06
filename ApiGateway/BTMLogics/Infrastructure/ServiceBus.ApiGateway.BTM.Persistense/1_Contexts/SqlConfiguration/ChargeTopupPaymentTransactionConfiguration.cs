using BTM.Domain.ChargeTopupPaymentTransaction;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
{
    public class ChargeTopupPaymentTransactionConfiguration : IEntityTypeConfiguration<ChargeTopupPaymentTransaction>
    {
        public void Configure(EntityTypeBuilder<ChargeTopupPaymentTransaction> builder)
        {
            #region ChargeTopupPayment

            builder
               .HasIndex(a => new { a.TransactionId })
               .HasName("IX_ChargeTopupPaymentTransaction_TransactionId");

            builder
                .HasIndex(a => new { a.IsSuccess })
                .HasName("IX_ChargeTopupPaymentTransaction_IsSuccess");

            builder
                .HasIndex(a => new { a.CreateDateTime })
                .HasName("IX_ChargeTopupPaymentTransaction_CreateDateTime");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_ChargeTopupPaymentTransaction_InsertDate");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_ChargeTopupPaymentTransaction_RequestId");

            builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasName("IX_ChargeTopupPaymentTransaction_BaseDateTime");

            builder
                .HasIndex(a => new { a.TransDate })
                .HasName("IX_ChargeTopupPaymentTransaction_TransDate");

            builder
              .HasIndex(a => new { a.SeqNumber })
              .HasName("IX_ChargeTopupPaymentTransaction_SeqNumber");

            builder
             .HasIndex(a => new { a.ReferenceNumber })
             .HasName("IX_ChargeTopupPaymentTransaction_ReferenceNumber");

            builder
            .HasIndex(a => new { a.UnqReferenceNumber })
            .HasName("IX_ChargeTopupPaymentTransaction_UnqReferenceNumber");

            builder
           .HasIndex(a => new { a.TransactionType })
           .HasName("IX_ChargeTopupPaymentTransaction_TransactionType");

            builder
          .HasIndex(a => new { a.RsCode })
          .HasName("IX_ChargeTopupPaymentTransaction_RsCode");


            builder.Property(p => p.TransactionId).HasMaxLength(450);
            builder.Property(p => p.Message).HasMaxLength(4000);
            builder.Property(p => p.RequestId).HasMaxLength(500);
            builder.Property(p => p.HashCardNumber).HasMaxLength(4000);
            builder.Property(p => p.EncryptCardNumber).HasMaxLength(4000);
            builder.Property(p => p.MaskCardNumber).HasMaxLength(50);
            builder.Property(p => p.Email).HasMaxLength(500);
            builder.Property(p => p.ClientIP).HasMaxLength(500);
            builder.Property(p => p.Terminal).HasMaxLength(100);
            builder.Property(p => p.ProductCode).HasMaxLength(100);
            builder.Property(p => p.Mobile).HasMaxLength(100);
            builder.Property(p => p.CardHolderMobileNo).HasMaxLength(100);
            builder.Property(p => p.AppName).HasMaxLength(1000);
            builder.Property(p => p.VerifyIndex).HasMaxLength(500);
            builder.Property(p => p.SeqNumber).HasMaxLength(1000);
            builder.Property(p => p.ReferenceNumber).HasMaxLength(1000);
            builder.Property(p => p.UnqReferenceNumber).HasMaxLength(1000);
            builder.Property(p => p.EndPointAddress).HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasMaxLength(25);

            #endregion

        }
    }
}
