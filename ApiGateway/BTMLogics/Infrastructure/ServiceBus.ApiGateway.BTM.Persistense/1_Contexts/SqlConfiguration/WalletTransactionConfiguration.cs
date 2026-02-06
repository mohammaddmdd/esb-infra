using Microsoft.EntityFrameworkCore;
using BTM.Domain.WalletTransactions;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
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

            builder.Property(p => p.TransactionId).HasMaxLength(450);
            builder.Property(p => p.Message).HasMaxLength(4000);
            builder.Property(p => p.RequestId).HasMaxLength(500);
            builder.Property(p => p.EndPointAddress).HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasMaxLength(25);
            builder.Property(p => p.RequestNo).HasMaxLength(250);
            builder.Property(p => p.HostKey).HasMaxLength(250);
            builder.Property(p => p.WalletAccountNumber).HasMaxLength(250);            
            builder.Property(p => p.TargetWalletAccountNo).HasMaxLength(250);
            builder.Property(p => p.Amount).HasMaxLength(250);
            builder.Property(p => p.Description).HasMaxLength(4000);            
            #endregion
        }
    }
}
