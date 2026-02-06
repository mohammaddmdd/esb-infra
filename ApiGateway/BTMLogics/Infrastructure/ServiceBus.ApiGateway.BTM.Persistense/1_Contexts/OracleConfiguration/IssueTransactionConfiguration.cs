using BTM.Domain.IssueTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration
{
    public class IssueTransactionConfiguration : IEntityTypeConfiguration<IssueTransaction>
    {
        public void Configure(EntityTypeBuilder<IssueTransaction> builder)
        {
            #region IssueTransaction

            builder
                .HasIndex(a => new { a.TransactionId })
                .HasDatabaseName("IX_IssueTransaction_TransactionId");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasDatabaseName("IX_IssueTransaction_InsertDate");

            builder
                .HasIndex(a => new { a.BillSerialNumber })
                .HasDatabaseName("IX_IssueTransaction_BillSerialNumber");

            builder
                .HasIndex(a => new { a.TransactionType })
                .HasDatabaseName("IX_IssueTransaction_TransactionType");

            builder
                .HasIndex(a => new { a.IsSuccess })
                .HasDatabaseName("IX_IssueTransaction_IsSuccess");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasDatabaseName("IX_IssueTransaction_RequestId");

            builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasDatabaseName("IX_IssueTransaction_BaseDateTime");

            builder.ToTable("ISSUETRANSACTION");
            builder.Property(p => p.TransactionId).HasColumnType("VARCHAR2").HasMaxLength(450);
            builder.Property(p => p.SourceAccountNumber).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.DocNumber).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.SecondDocNumber).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.PaymentId).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.SecondPaymentId).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.DestinationTransferInfoList).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.ErrorCode).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.TransactionCode).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.Message).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.BillSerialNumber).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.SecondaryBillSerialNumber).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.RequestId).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.Branch).HasColumnType("VARCHAR2").HasMaxLength(20).IsUnicode();
            builder.Property(p => p.EndPointAddress).HasColumnType("VARCHAR2").HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasColumnType("VARCHAR2").HasMaxLength(25);
            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.BaseDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.CreateDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.MetaData).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.TransferType).HasColumnType("VARCHAR2").HasMaxLength(250);

            #endregion

        }
    }
}
