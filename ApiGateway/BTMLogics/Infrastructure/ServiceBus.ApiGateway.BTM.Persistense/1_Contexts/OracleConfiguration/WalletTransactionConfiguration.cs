using Microsoft.EntityFrameworkCore;
using BTM.Domain.WalletTransactions;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration
{
    public class WalletTransactionConfiguration : IEntityTypeConfiguration<WalletTransaction>
    {
        public void Configure(EntityTypeBuilder<WalletTransaction> builder)
        {

            #region WalletTransaction

            builder
               .HasIndex(a => new { a.TransactionId })
               .HasDatabaseName("IX_WalletTransaction_TransactionId");

            builder
               .HasIndex(a => new { a.IsSuccess })
               .HasDatabaseName("IX_WalletTransaction_IsSuccess");

            builder
               .HasIndex(a => new { a.CreateDateTime })
               .HasDatabaseName("IX_WalletTransaction_CreateDateTime");

            builder
               .HasIndex(a => new { a.InsertDate })
               .HasDatabaseName("IX_WalletTransaction_InsertDate");

            builder
               .HasIndex(a => new { a.RequestId })
               .HasDatabaseName("IX_WalletTransaction_RequestId");

            builder
               .HasIndex(a => new { a.BaseDateTime })
               .HasDatabaseName("IX_WalletTransaction_BaseDateTime");

            builder
               .HasIndex(a => new { a.TransactionType })
               .HasDatabaseName("IX_WalletTransaction_TransactionType");

            builder
               .HasIndex(a => new { a.RsCode })
               .HasDatabaseName("IX_WalletTransaction_RsCode");

            builder
              .HasIndex(a => new { a.RequestNo })
              .HasDatabaseName("IX_WalletTransaction_RequestNo");

            builder
             .HasIndex(a => new { a.HostKey })
             .HasDatabaseName("IX_WalletTransaction_HostKey");

            builder
             .HasIndex(a => new { a.WalletAccountNumber })
             .HasDatabaseName("IX_WalletTransaction_WalletAccountNumber");            

            builder
              .HasIndex(a => new { a.TargetWalletAccountNo })
              .HasDatabaseName("IX_WalletTransaction_TargetWalletAccountNo");

            builder
             .HasIndex(a => new { a.Amount })
             .HasDatabaseName("IX_WalletTransaction_Amount");                      

            builder.ToTable("WALLETTRANSACTIONS");
            builder.Property(p => p.TransactionId).HasColumnType("VARCHAR2").HasMaxLength(450);
            builder.Property(p => p.Message).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.RequestId).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.RequestNo).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.WalletAccountNumber).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();           
            builder.Property(p => p.TargetWalletAccountNo).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.HostKey).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.Amount).HasColumnType("VARCHAR2").HasMaxLength(500);
            builder.Property(p => p.Description).HasColumnType("NCLOB").IsUnicode();           
            builder.Property(p => p.EndPointAddress).HasColumnType("VARCHAR2").HasMaxLength(250).IsUnicode();
            builder.Property(p => p.DestinationZone).HasColumnType("VARCHAR2").HasMaxLength(25).IsUnicode();
            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.BaseDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.CreateDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.ErrorCode).HasColumnType("NCLOB").IsUnicode();

            #endregion
        }
    }
}
