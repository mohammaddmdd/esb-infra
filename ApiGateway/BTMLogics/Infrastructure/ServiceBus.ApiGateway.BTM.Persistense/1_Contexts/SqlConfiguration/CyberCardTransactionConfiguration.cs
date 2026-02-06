using BTM.Domain.CyberCardTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
{
    public class CyberCardTransactionConfiguration : IEntityTypeConfiguration<CyberCardTransaction>
    {
        public void Configure(EntityTypeBuilder<CyberCardTransaction> builder)
        {

            #region CyberCardTransaction

            builder
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_CyberCardTransactions_TransactionId");

            builder
                .HasIndex(a => new { a.TransactionType })
                .HasName("IX_CyberCardTransactions_TransactionType");

            builder
                .HasIndex(a => new { a.IsSuccess })
                .HasName("IX_CyberCardTransactions_IsSuccess");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_CyberCardTransactions_InsertDate");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_CyberCardTransactions_RequestId");

            builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasName("IX_CyberCardTransactions_BaseDateTime");

            builder.Property(p => p.TransactionId).HasMaxLength(450);
            builder.Property(p => p.Message).HasMaxLength(4000);
            builder.Property(p => p.RequestId).HasMaxLength(500);
            builder.Property(p => p.ReferenceNumber).HasMaxLength(50);
            builder.Property(p => p.ErrorCode).HasMaxLength(50);
            builder.Property(p => p.EndPointAddress).HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasMaxLength(25);

            #endregion


        }
    }
}
