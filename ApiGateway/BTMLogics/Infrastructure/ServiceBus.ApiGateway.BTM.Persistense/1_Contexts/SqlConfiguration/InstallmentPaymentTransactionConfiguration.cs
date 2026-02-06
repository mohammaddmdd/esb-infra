using BTM.Domain.InstallmentPaymentTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
{
    public class InstallmentPaymentTransactionConfiguration : IEntityTypeConfiguration<InstallmentPaymentTransaction>
    {
        public void Configure(EntityTypeBuilder<InstallmentPaymentTransaction> builder)
        {
            #region InstallmentPaymentTransaction

            builder
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_InstallmentPaymentTransaction_TransactionId");

            builder
                .HasIndex(a => new { a.TransactionType })
                .HasName("IX_InstallmentPaymentTransaction_TransactionType");

            builder
                .HasIndex(a => new { a.IsSuccess })
                .HasName("IX_InstallmentPaymentTransaction_IsSuccess");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_InstallmentPaymentTransaction_InsertDate");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_InstallmentPaymentTransaction_RequestId");

            builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasName("IX_InstallmentPaymentTransaction_BaseDateTime");

            builder.Property(p => p.TransactionId).HasMaxLength(450);
            builder.Property(p => p.SourceAccount).HasMaxLength(50);
            builder.Property(p => p.TransactionCode).HasMaxLength(500);
            builder.Property(p => p.EffectiveDate).HasMaxLength(30);
            builder.Property(p => p.FileNumber).HasMaxLength(500);
            builder.Property(p => p.Type).HasMaxLength(250);
            builder.Property(p => p.ErrorCode).HasMaxLength(50);
            builder.Property(p => p.Message).HasMaxLength(4000);
            builder.Property(p => p.RequestId).HasMaxLength(500);
            builder.Property(p => p.DocumentNumber).HasMaxLength(250);
            builder.Property(p => p.TrackerId).HasMaxLength(250);
            builder.Property(p => p.EndPointAddress).HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasMaxLength(25);
            builder.Property(p => p.Location).HasMaxLength(500);

            #endregion

        }
    }
}
