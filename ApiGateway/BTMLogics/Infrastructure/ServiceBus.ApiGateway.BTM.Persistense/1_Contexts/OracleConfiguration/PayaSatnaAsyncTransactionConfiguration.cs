using BTM.Domain.PayaSatnaAsyncTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration
{
    public class PayaSatnaAsyncTransactionConfiguration : IEntityTypeConfiguration<PayaSatnaAsyncTransaction>
    {
        public void Configure(EntityTypeBuilder<PayaSatnaAsyncTransaction> builder)
        {
            #region PayaTransaction

            builder
                .HasIndex(a => new { a.TransactionId })
                .HasDatabaseName("IX_PayaSatnaAsyncTransaction_TransactionId");

            builder
                .HasIndex(a => new { a.TransactionType })
                .HasDatabaseName("IX_PayaSatnaAsyncTransaction_TransactionType");

            builder
                .HasIndex(a => new { a.IsSuccess })
                .HasDatabaseName("IX_PayaSatnaAsyncTransaction_IsSuccess");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasDatabaseName("IX_PayaSatnaAsyncTransaction_InsertDate");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasDatabaseName("IX_PayaSatnaAsyncTransaction_RequestId");

            builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasDatabaseName("IX_PayaSatnaAsyncTransaction_BaseDateTime");

            builder.ToTable("PAYASATNAASYNCTRANSACTIONS");
            builder.Property(p => p.TransactionId).HasColumnType("VARCHAR2").HasMaxLength(450);
            builder.Property(p => p.EndToEndId).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.CustomerNumber).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.DestinationIBAN).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.NationalCode).HasColumnType("VARCHAR2").HasMaxLength(20).IsUnicode();
            builder.Property(p => p.Amount).HasColumnType("NUMBER(18,2)");
            builder.Property(p => p.SourceDepositNumber).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.TransactionDate).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.ReceiverFullName).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.TransactionBillNumber).HasColumnType("VARCHAR2").HasMaxLength(250).IsUnicode();
            builder.Property(p => p.Message).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.RequestId).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.EndPointAddress).HasColumnType("VARCHAR2").HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasColumnType("VARCHAR2").HasMaxLength(25);
            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.BaseDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.CreateDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.Description).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.ErrorCode).HasColumnType("NCLOB");
            #endregion
        }
    }
}
