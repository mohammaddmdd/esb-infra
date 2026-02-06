using BTM.Domain.CancelTransferPayaTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
{
    public class CancelTransferPayaTransactionConfiguration : IEntityTypeConfiguration<CancelTransferPayaTransaction>
    {
        public void Configure(EntityTypeBuilder<CancelTransferPayaTransaction> builder)
        {

            #region CancelTransferPaya

            builder
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_CancelTransferPayaTransaction_TransactionId");

            builder
               .HasIndex(a => new { a.IsSuccess })
               .HasName("IX_CancelTransferPayaTransaction_IsSuccess");

            builder
               .HasIndex(a => new { a.CreateDateTime })
               .HasName("IX_CancelTransferPayaTransaction_CreateDateTime");

            builder
               .HasIndex(a => new { a.InsertDate })
               .HasName("IX_CancelTransferPayaTransaction_InsertDate");

            builder
               .HasIndex(a => new { a.RequestId })
               .HasName("IX_CancelTransferPayaTransaction_RequestId");

            builder
               .HasIndex(a => new { a.BaseDateTime })
               .HasName("IX_CancelTransferPayaTransaction_BaseDateTime");

            builder
               .HasIndex(a => new { a.TransactionType })
               .HasName("IX_CancelTransferPayaTransaction_TransactionType");

            builder
               .HasIndex(a => new { a.RsCode })
               .HasName("IX_CancelTransferPayaTransaction_RsCode");

            builder.Property(p => p.TransactionId).HasMaxLength(450);
            builder.Property(p => p.Message).HasMaxLength(4000);
            builder.Property(p => p.RequestId).HasMaxLength(500);
            builder.Property(p => p.ErrorCode).HasMaxLength(300);
            builder.Property(p => p.EndToEndId).HasMaxLength(300);
            builder.Property(p => p.EndPointAddress).HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasMaxLength(25);

            #endregion

        }
    }
}
