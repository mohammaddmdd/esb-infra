using BTM.Domain.FileTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration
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

            builder.ToTable("FILETRANSACTIONS");
            builder.Property(p => p.TransactionId).HasColumnType("VARCHAR2").HasMaxLength(450);
            builder.Property(p => p.Message).HasColumnType("NCLOB");
            builder.Property(p => p.RequestId).HasColumnType("VARCHAR2").HasMaxLength(500);
            builder.Property(p => p.TransactionCode).HasColumnType("VARCHAR2").HasMaxLength(500);
            builder.Property(p => p.FileUniqueIdentifier).HasColumnType("VARCHAR2").HasMaxLength(100);
            builder.Property(p => p.SenderDepositNumber).HasColumnType("VARCHAR2").HasMaxLength(50);
            builder.Property(p => p.SenderCustomerNumber).HasColumnType("VARCHAR2").HasMaxLength(50);
            builder.Property(p => p.TransferMoneyBillNumber).HasColumnType("VARCHAR2").HasMaxLength(100);
            builder.Property(p => p.EndPointAddress).HasColumnType("VARCHAR2").HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasColumnType("VARCHAR2").HasMaxLength(25);
            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.BaseDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.CreateDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.ErrorCode).HasColumnType("NCLOB");

            #endregion

        }
    }
}
