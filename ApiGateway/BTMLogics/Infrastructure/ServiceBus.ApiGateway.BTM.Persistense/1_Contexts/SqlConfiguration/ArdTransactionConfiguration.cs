using BTM.Domain.ArdPayments.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
{
    public class ArdTransactionConfiguration : IEntityTypeConfiguration<ArdTransaction>
    {
        public void Configure(EntityTypeBuilder<ArdTransaction> builder)
        {
            #region ArdTransaction

            builder
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_ArdTransaction_TransactionId");

            builder
                .HasIndex(a => new { a.TokenId })
                .HasName("IX_ArdTransaction_TokenId");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_ArdTransaction_InsertDate");

            builder
                .HasIndex(a => new { a.IsSuccess })
                .HasName("IX_ArdTransaction_IsSuccess");

            builder
                .HasIndex(a => new { a.State })
                .HasName("IX_ArdTransaction_State");

            builder
                .HasIndex(a => new { a.TransactionType })
                .HasName("IX_ArdTransaction_TransactionType");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_ArdTransaction_RequestId");

            builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasName("IX_ArdTransaction_BaseDateTime");

            builder.Property(p => p.TransactionId).HasMaxLength(450);
            builder.Property(p => p.SourceAccountNumber).HasMaxLength(50);
            builder.Property(p => p.DocNumber).HasMaxLength(500);
            builder.Property(p => p.PaymentId).HasMaxLength(500);
            builder.Property(p => p.SecondPaymentId).HasMaxLength(500);
            builder.Property(p => p.DestinationTransferInfoList).HasMaxLength(4000);
            builder.Property(p => p.EscrowAccountNumber).HasMaxLength(50);
            builder.Property(p => p.SecondDocNumber).HasMaxLength(500);
            builder.Property(p => p.ErrorCode).HasMaxLength(50);
            builder.Property(p => p.TransactionCode).HasMaxLength(500);
            builder.Property(p => p.Message).HasMaxLength(4000);
            builder.Property(p => p.BillSerialNumber).HasMaxLength(500);
            builder.Property(p => p.SecondaryBillSerialNumber).HasMaxLength(500);
            builder.Property(p => p.TokenId).HasMaxLength(450);
            builder.Property(p => p.RequestId).HasMaxLength(500);
            builder.Property(p => p.DestinationZone).HasColumnType("nvarchar(25)");
            builder.Property(p => p.EndPointAddress).HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasMaxLength(25);

            #endregion

        }
    }
}
