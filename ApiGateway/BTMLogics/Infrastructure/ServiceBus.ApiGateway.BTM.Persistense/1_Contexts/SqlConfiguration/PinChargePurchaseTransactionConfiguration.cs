using BTM.Domain.PinChargePurchaseTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
{
    public class PinChargePurchaseTransactionConfiguration : IEntityTypeConfiguration<PinChargePurchaseTransaction>
    {
        public void Configure(EntityTypeBuilder<PinChargePurchaseTransaction> builder)
        {

            #region PinChargePurchaseTransaction

            builder
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_PinChargePurchaseTransaction_TransactionId");

            builder
                .HasIndex(a => new { a.TransactionType })
                .HasName("IX_PinChargePurchaseTransaction_TransactionType");

            builder
                .HasIndex(a => new { a.IsSuccess })
                .HasName("IX_PinChargePurchaseTransaction_IsSuccess");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_PinChargePurchaseTransaction_InsertDate");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_PinChargePurchaseTransaction_RequestId");

            builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasName("IX_PinChargePurchaseTransaction_BaseDateTime");

            builder
                        .HasIndex(a => new { a.UserTid })
                        .HasName("IX_PinChargePurchaseTransaction_UserTid");

            builder
                        .HasIndex(a => new { a.ReferenceId })
                        .HasName("IX_PinChargePurchaseTransaction_ReferenceId");

            builder.Property(p => p.TransactionId).HasMaxLength(450);
            builder.Property(p => p.ReferenceId).HasMaxLength(50);
            builder.Property(p => p.NationalCode).HasMaxLength(20);
            builder.Property(p => p.Count).HasMaxLength(10);
            builder.Property(p => p.ProductId).HasMaxLength(10);
            builder.Property(p => p.UserTid).HasMaxLength(50);
            builder.Property(p => p.MobileNumber).HasMaxLength(20);
            builder.Property(p => p.ErrorCode).HasMaxLength(50);
            builder.Property(p => p.EChargeId).HasMaxLength(500);
            builder.Property(p => p.Message).HasMaxLength(4000);
            builder.Property(p => p.RequestId).HasMaxLength(500);
            builder.Property(p => p.EndPointAddress).HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasMaxLength(25);

            #endregion
        }
    }
}
