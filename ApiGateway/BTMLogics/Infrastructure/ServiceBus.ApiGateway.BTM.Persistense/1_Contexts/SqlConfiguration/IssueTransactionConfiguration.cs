using BTM.Domain.IssueTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
{
    public class IssueTransactionConfiguration : IEntityTypeConfiguration<IssueTransaction>
    {
        public void Configure(EntityTypeBuilder<IssueTransaction> builder)
        {
            #region IssueTransaction

            builder
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_IssueTransaction_TransactionId");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_IssueTransaction_InsertDate");

            builder
                .HasIndex(a => new { a.BillSerialNumber })
                .HasName("IX_IssueTransaction_BillSerialNumber");

            builder
                .HasIndex(a => new { a.TransactionType })
                .HasName("IX_IssueTransaction_TransactionType");

            builder
                .HasIndex(a => new { a.IsSuccess })
                .HasName("IX_IssueTransaction_IsSuccess");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_IssueTransaction_RequestId");

            builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasName("IX_IssueTransaction_BaseDateTime");

            builder.Property(p => p.TransactionId).HasMaxLength(450);
            builder.Property(p => p.SourceAccountNumber).HasMaxLength(50);
            builder.Property(p => p.DocNumber).HasMaxLength(500);
            builder.Property(p => p.SecondDocNumber).HasMaxLength(500);
            builder.Property(p => p.PaymentId).HasMaxLength(500);
            builder.Property(p => p.SecondPaymentId).HasMaxLength(500);
            builder.Property(p => p.DestinationTransferInfoList).HasMaxLength(4000);
            builder.Property(p => p.ErrorCode).HasMaxLength(50);
            builder.Property(p => p.TransactionCode).HasMaxLength(500);
            builder.Property(p => p.Message).HasMaxLength(4000);
            builder.Property(p => p.BillSerialNumber).HasMaxLength(500);
            builder.Property(p => p.SecondaryBillSerialNumber).HasMaxLength(500);
            builder.Property(p => p.RequestId).HasMaxLength(500);
            builder.Property(p => p.Branch).HasMaxLength(20);
            builder.Property(p => p.EndPointAddress).HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasMaxLength(25);
            builder.Property(p => p.TransferType).HasMaxLength(250);

            #endregion

        }
    }
}
