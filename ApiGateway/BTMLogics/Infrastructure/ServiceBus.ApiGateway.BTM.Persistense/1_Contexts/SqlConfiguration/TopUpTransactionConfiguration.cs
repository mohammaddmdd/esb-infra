using BTM.Domain.TopUpTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
{
    public class TopUpTransactionConfiguration : IEntityTypeConfiguration<TopUpTransaction>
    {
        public void Configure(EntityTypeBuilder<TopUpTransaction> builder)
        {
            #region TopUpTransaction

            builder
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_TopUpTransaction_TransactionId");

            builder
                .HasIndex(a => new { a.TransactionType })
                .HasName("IX_TopUpTransaction_TransactionType");

            builder
                .HasIndex(a => new { a.IsSuccess })
                .HasName("IX_TopUpTransaction_IsSuccess");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_TopUpTransaction_InsertDate");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_TopUpTransaction_RequestId");

            builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasName("IX_TopUpTransaction_BaseDateTime");

            builder
                        .HasIndex(a => new { a.UserTid })
                        .HasName("IX_TopUpTransaction_UserTid");

            builder
                        .HasIndex(a => new { a.ReferenceId })
                        .HasName("IX_TopUpTransaction_ReferenceId");
            builder.Property(p => p.TransactionId).HasMaxLength(450);
            builder.Property(p => p.RefillTransactionId).HasMaxLength(500);
            builder.Property(p => p.Amount).HasMaxLength(50);
            builder.Property(p => p.MobileNumber).HasMaxLength(20);
            builder.Property(p => p.MobileNumber).HasMaxLength(20);
            builder.Property(p => p.TransactionDate).HasMaxLength(30);
            builder.Property(p => p.ChargeType).HasMaxLength(20);
            builder.Property(p => p.TerminalType).HasMaxLength(10);
            builder.Property(p => p.TerminalName).HasMaxLength(100);
            builder.Property(p => p.ErrorCode).HasMaxLength(50);
            builder.Property(p => p.Message).HasMaxLength(4000);
            builder.Property(p => p.RequestId).HasMaxLength(500);
            builder.Property(p => p.EchargeId).HasMaxLength(500);
            builder.Property(p => p.UserTid).HasMaxLength(50);
            builder.Property(p => p.ReferenceId).HasMaxLength(50);
            builder.Property(p => p.EndPointAddress).HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasMaxLength(25);

            #endregion

        }
    }
}
