using BTM.Domain.FileTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
{
    public class FileTransactionConfiguration : IEntityTypeConfiguration<FileTransaction>
    {
        public void Configure(EntityTypeBuilder<FileTransaction> builder)
        {

            #region FileTransaction

            builder
               .HasIndex(a => new { a.TransactionId })
               .HasDatabaseName("IX_FileTransactions_TransactionId");

            builder
                .HasIndex(a => new { a.TransactionCode })
                .HasDatabaseName("IX_FileTransactions_TransactionCode");

            builder
                .HasIndex(a => new { a.FileUniqueIdentifier })
                .HasDatabaseName("IX_FileTransactions_FileUniqueIdentifier");

            builder
                .HasIndex(a => new { a.IsSuccess })
                .HasDatabaseName("IX_FileTransactions_IsSuccess");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasDatabaseName("IX_FileTransactions_InsertDate");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasDatabaseName("IX_FileTransactions_RequestId");

            builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasDatabaseName("IX_FileTransactions_BaseDateTime");

            builder.Property(p => p.TransactionId).HasMaxLength(450);
            builder.Property(p => p.Message).HasMaxLength(4000);
            builder.Property(p => p.RequestId).HasMaxLength(500);
            builder.Property(p => p.TransactionCode).HasMaxLength(500);
            builder.Property(p => p.FileUniqueIdentifier).HasMaxLength(100);
            builder.Property(p => p.SenderDepositNumber).HasMaxLength(50);
            builder.Property(p => p.SenderCustomerNumber).HasMaxLength(50);
            builder.Property(p => p.TransferMoneyBillNumber).HasMaxLength(100);
            builder.Property(p => p.EndPointAddress).HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasMaxLength(25);


            #endregion

        }
    }
}
