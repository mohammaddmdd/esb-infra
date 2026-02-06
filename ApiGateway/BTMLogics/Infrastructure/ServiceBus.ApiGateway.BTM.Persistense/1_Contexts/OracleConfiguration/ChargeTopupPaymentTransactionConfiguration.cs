using BTM.Domain.ChargeTopupPaymentTransaction;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration
{
    public class ChargeTopupPaymentTransactionConfiguration : IEntityTypeConfiguration<ChargeTopupPaymentTransaction>
    {
        public void Configure(EntityTypeBuilder<ChargeTopupPaymentTransaction> builder)
        {
            #region ChargeTopupPayment

            builder
               .HasIndex(a => new { a.TransactionId })
               .HasDatabaseName("IX_ChargeTopupPaymentTransaction_TransactionId");

            builder
                .HasIndex(a => new { a.IsSuccess })
                .HasDatabaseName("IX_ChargeTopupPaymentTransaction_IsSuccess");

            builder
                .HasIndex(a => new { a.CreateDateTime })
                .HasDatabaseName("IX_ChargeTopupPaymentTransaction_CreateDateTime");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasDatabaseName("IX_ChargeTopupPaymentTransaction_InsertDate");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasDatabaseName("IX_ChargeTopupPaymentTransaction_RequestId");

            builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasDatabaseName("IX_ChargeTopupPaymentTransaction_BaseDateTime");

            builder
                .HasIndex(a => new { a.TransDate })
                .HasDatabaseName("IX_ChargeTopupPaymentTransaction_TransDate");

            builder
              .HasIndex(a => new { a.SeqNumber })
              .HasDatabaseName("IX_ChargeTopupPaymentTransaction_SeqNumber");

            builder
             .HasIndex(a => new { a.ReferenceNumber })
             .HasDatabaseName("IX_ChargeTopupPaymentTransaction_ReferenceNumber");

            builder
            .HasIndex(a => new { a.UnqReferenceNumber })
            .HasDatabaseName("IX_ChargeTopupPaymentTransaction_UnqReferenceNumber");

            builder
           .HasIndex(a => new { a.TransactionType })
           .HasDatabaseName("IX_ChargeTopupPaymentTransaction_TransactionType");

            builder
          .HasIndex(a => new { a.RsCode })
          .HasDatabaseName("IX_ChargeTopupPaymentTransaction_RsCode");

            builder.ToTable("CHARGETOPUPPAYMENTTRANSACTIONS");
            builder.Property(p => p.TransactionId).HasColumnType("VARCHAR2").HasMaxLength(450);
            builder.Property(p => p.Message).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.RequestId).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.HashCardNumber).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.EncryptCardNumber).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.MaskCardNumber).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.Email).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.ClientIP).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.Terminal).HasColumnType("VARCHAR2").HasMaxLength(100).IsUnicode();
            builder.Property(p => p.ProductCode).HasColumnType("VARCHAR2").HasMaxLength(100).IsUnicode();
            builder.Property(p => p.Mobile).HasColumnType("VARCHAR2").HasMaxLength(100).IsUnicode();
            builder.Property(p => p.CardHolderMobileNo).HasColumnType("VARCHAR2").HasMaxLength(100).IsUnicode();
            builder.Property(p => p.AppName).HasColumnType("VARCHAR2").HasMaxLength(1000).IsUnicode();
            builder.Property(p => p.VerifyIndex).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.SeqNumber).HasColumnType("VARCHAR2").HasMaxLength(1000).IsUnicode();
            builder.Property(p => p.ReferenceNumber).HasMaxLength(1000).IsUnicode();
            builder.Property(p => p.UnqReferenceNumber).HasMaxLength(1000).IsUnicode();
            builder.Property(p => p.EndPointAddress).HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasMaxLength(25);
            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.BaseDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.CreateDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.TransDate).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.TransactionDate).HasColumnType("TIMESTAMP").HasMaxLength(6);

            #endregion
        }
    }
}
