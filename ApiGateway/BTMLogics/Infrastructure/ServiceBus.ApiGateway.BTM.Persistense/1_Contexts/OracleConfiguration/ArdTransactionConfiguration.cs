using BTM.Domain.ArdPayments.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration
{
    public class ArdTransactionConfiguration : IEntityTypeConfiguration<ArdTransaction>
    {
        public void Configure(EntityTypeBuilder<ArdTransaction> builder)
        {
            #region ArdTransaction

            builder
                .HasIndex(a => new { a.TransactionId })
                .HasDatabaseName("IX_ArdTransaction_TransactionId");

            builder
                .HasIndex(a => new { a.TokenId })
                .HasDatabaseName("IX_ArdTransaction_TokenId");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasDatabaseName("IX_ArdTransaction_InsertDate");

            builder
                .HasIndex(a => new { a.IsSuccess })
                .HasDatabaseName("IX_ArdTransaction_IsSuccess");

            builder
                .HasIndex(a => new { a.State })
                .HasDatabaseName("IX_ArdTransaction_State");

            builder
                .HasIndex(a => new { a.TransactionType })
                .HasDatabaseName("IX_ArdTransaction_TransactionType");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasDatabaseName("IX_ArdTransaction_RequestId");

            builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasDatabaseName("IX_ArdTransaction_BaseDateTime");

            builder.ToTable("ARDTRANSACTIONS");
            builder.Property(p => p.TransactionId).HasColumnType("VARCHAR2").HasMaxLength(450);
            builder.Property(p => p.SourceAccountNumber).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.DocNumber).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.PaymentId).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.SecondPaymentId).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.DestinationTransferInfoList).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.EscrowAccountNumber).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.SecondDocNumber).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.ErrorCode).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.TransactionCode).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.Message).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.BillSerialNumber).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.SecondaryBillSerialNumber).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.TokenId).HasColumnType("VARCHAR2").HasMaxLength(450).IsUnicode();
            builder.Property(p => p.RequestId).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.DestinationZone).HasColumnType("VARCHAR2").HasMaxLength(25);
            builder.Property(p => p.EndPointAddress).HasColumnType("VARCHAR2").HasMaxLength(250);
            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.BaseDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.CreateDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();

            #endregion

        }
    }
}
