using BTM.Domain.CommissionTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
{
    public class CommissionTransactionConfiguration : IEntityTypeConfiguration<CommissionTransaction>
    {
        public void Configure(EntityTypeBuilder<CommissionTransaction> builder)
        {

            #region CommissionTransaction

            builder
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_CommissionTransactions_TransactionId");

            builder
                .HasIndex(a => new { a.TransactionType })
                .HasName("IX_CommissionTransactions_TransactionType");

            builder
                .HasIndex(a => new { a.IsSuccess })
                .HasName("IX_CommissionTransactions_IsSuccess");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_CommissionTransactions_InsertDate");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_CommissionTransactions_RequestId");

            builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasName("IX_CommissionTransactions_BaseDateTime");

            builder.Property(p => p.TransactionId).HasMaxLength(450);
            builder.Property(p => p.Message).HasMaxLength(4000);
            builder.Property(p => p.RequestId).HasMaxLength(500);
            builder.Property(p => p.DocumentitemType).HasMaxLength(50);
            builder.Property(p => p.DocumentitemValue).HasMaxLength(50);
            builder.Property(p => p.CommissionCode).HasMaxLength(50);
            builder.Property(p => p.ReceiveOrReverse).HasMaxLength(50);
            builder.Property(p => p.DocumentNumber).HasMaxLength(500);
            builder.Property(p => p.TransactionCode).HasMaxLength(500);
            builder.Property(p => p.EndPointAddress).HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasMaxLength(25);
            builder.Property(p => p.ReturnOnlyCommissionAmount).HasColumnType("BIT").HasMaxLength(1);

            #endregion

        }
    }
}
