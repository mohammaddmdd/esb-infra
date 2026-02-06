using BTM.Domain.PolPaymentOrderTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
{
    public class PolPaymentOrderTransactionConfiguration : IEntityTypeConfiguration<PolPaymentOrderTransaction>
    {
        public void Configure(EntityTypeBuilder<PolPaymentOrderTransaction> builder)
        {

            #region PolPaymentOrderTransaction

            builder
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_PolPaymentOrderTransaction_TransactionId");

            builder
                .HasIndex(a => new { a.IsSuccess })
                .HasName("IX_PolPaymentOrderTransaction_IsSuccess");

            builder
                .HasIndex(a => new { a.CreateDateTime })
                .HasName("IX_PolPaymentOrderTransaction_CreateDateTime");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_PolPaymentOrderTransaction_InsertDate");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_PolPaymentOrderTransaction_RequestId");

            builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasName("IX_PolPaymentOrderTransaction_BaseDateTime");

            builder.Property(p => p.TransactionId).HasMaxLength(450);
            builder.Property(p => p.ErrorCode).HasMaxLength(50);
            builder.Property(p => p.Message).HasMaxLength(4000);
            builder.Property(p => p.RequestId).HasMaxLength(500);
            builder.Property(p => p.Identifier).HasMaxLength(500);
            builder.Property(p => p.CustomerNumber).HasMaxLength(50);
            builder.Property(p => p.DestIBAN).HasMaxLength(50);
            builder.Property(p => p.Description).HasMaxLength(4000);
            builder.Property(p => p.ReferenceNumber).HasMaxLength(500);
            builder.Property(p => p.CreditorFullName).HasMaxLength(4000);
            builder.Property(p => p.PaymentId).HasMaxLength(500);
            builder.Property(p => p.EffectiveDate).HasMaxLength(50);
            builder.Property(p => p.EndPointAddress).HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasMaxLength(25);

            #endregion
        }
    }
}
