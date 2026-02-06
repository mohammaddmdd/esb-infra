using BTM.Domain.ReceivePodInstallmentTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
{
    public class ReceivePodInstallmentTransactionConfiguration : IEntityTypeConfiguration<ReceivePodInstallmentTransaction>
    {
        public void Configure(EntityTypeBuilder<ReceivePodInstallmentTransaction> builder)
        {
            #region ReceivePodInstallmentTransaction

            builder
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_ReceivePodInstallmentTransaction_TransactionId");

            builder
                .HasIndex(a => new { a.TransactionType })
                .HasName("IX_ReceivePodInstallmentTransaction_TransactionType");

            builder
                .HasIndex(a => new { a.IsSuccess })
                .HasName("IX_ReceivePodInstallmentTransaction_IsSuccess");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_ReceivePodInstallmentTransaction_InsertDate");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_ReceivePodInstallmentTransaction_RequestId");

            builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasName("IX_ReceivePodInstallmentTransaction_BaseDateTime");

            builder.Property(p => p.TransactionId).HasMaxLength(450);
            builder.Property(p => p.SourceAccount).HasMaxLength(50);
            builder.Property(p => p.TransactionCode).HasMaxLength(500);
            builder.Property(p => p.EffectiveDate).HasMaxLength(30);
            builder.Property(p => p.FileNumber).HasMaxLength(500);
            builder.Property(p => p.Type).HasMaxLength(250);
            builder.Property(p => p.ErrorCode).HasMaxLength(50);
            builder.Property(p => p.Message).HasMaxLength(4000);
            builder.Property(p => p.RequestId).HasMaxLength(500);
            builder.Property(p => p.AssuranceSerials).HasMaxLength(1500);
            builder.Property(p => p.UsedCosts).HasMaxLength(1500);
            builder.Property(p => p.Location).HasMaxLength(50);
            builder.Property(p => p.EndPointAddress).HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasMaxLength(25);
            builder.Property(p => p.InterestSourceAccount).HasMaxLength(50);

            #endregion

        }
    }
}
