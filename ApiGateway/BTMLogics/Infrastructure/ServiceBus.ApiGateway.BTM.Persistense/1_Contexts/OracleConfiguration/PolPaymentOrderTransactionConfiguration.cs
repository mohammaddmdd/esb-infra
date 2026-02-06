using BTM.Domain.PolPaymentOrderTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration
{
    public class PolPaymentOrderTransactionConfiguration : IEntityTypeConfiguration<PolPaymentOrderTransaction>
    {
        public void Configure(EntityTypeBuilder<PolPaymentOrderTransaction> builder)
        {

            #region PolPaymentOrderTransaction

            builder
                .HasIndex(a => new { a.TransactionId })
                .HasDatabaseName("IX_PolPaymentOrderTransaction_TransactionId");

            builder
                .HasIndex(a => new { a.IsSuccess })
                .HasDatabaseName("IX_PolPaymentOrderTransaction_IsSuccess");

            builder
                .HasIndex(a => new { a.CreateDateTime })
                .HasDatabaseName("IX_PolPaymentOrderTransaction_CreateDateTime");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasDatabaseName("IX_PolPaymentOrderTransaction_InsertDate");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasDatabaseName("IX_PolPaymentOrderTransaction_RequestId");

            builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasDatabaseName("IX_PolPaymentOrderTransaction_BaseDateTime");

            builder.ToTable("POLPAYMENTORDERTRANSACTIONS");
            builder.Property(p => p.TransactionId).HasColumnType("VARCHAR2").HasMaxLength(450);
            builder.Property(p => p.ErrorCode).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.Message).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.RequestId).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.Identifier).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.CustomerNumber).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.DestIBAN).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.Description).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.ReferenceNumber).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.CreditorFullName).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.PaymentId).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.EffectiveDate).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.EndPointAddress).HasColumnType("VARCHAR2").HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasColumnType("VARCHAR2").HasMaxLength(25);
            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.BaseDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.CreateDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();

            #endregion

        }
    }
}
