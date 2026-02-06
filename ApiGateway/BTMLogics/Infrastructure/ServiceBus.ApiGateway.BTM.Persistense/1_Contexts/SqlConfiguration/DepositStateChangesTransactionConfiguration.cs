using BTM.Domain.DepositStateChangesTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
{
    public class DepositStateChangesTransactionConfiguration : IEntityTypeConfiguration<DepositStateChangesTransaction>
    {
        public void Configure(EntityTypeBuilder<DepositStateChangesTransaction> builder)
        {

            #region DepositStateChangesTransaction

            builder
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_DepositStateChangesTransaction_TransactionId");

            builder
                .HasIndex(a => new { a.TransactionType })
                .HasName("IX_DepositStateChangesTransaction_TransactionType");

            builder
                .HasIndex(a => new { a.IsSuccess })
                .HasName("IX_DepositStateChangesTransaction_IsSuccess");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_DepositStateChangesTransaction_InsertDate");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_DepositStateChangesTransaction_RequestId");

            builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasName("IX_DepositStateChangesTransaction_BaseDateTime");

            builder
              .HasIndex(a => new { a.TrackingCode })
              .HasName("IX_DepositStateChangesTransaction_TrackingCode");

            builder.Property(p => p.TransactionId).HasMaxLength(450);
            builder.Property(p => p.AccountNumber).HasMaxLength(50);
            builder.Property(p => p.TransactionCode).HasMaxLength(500);
            builder.Property(p => p.DueDate).HasMaxLength(30);
            builder.Property(p => p.LetterNumber).HasMaxLength(500);
            builder.Property(p => p.PersonCode).HasMaxLength(50);
            builder.Property(p => p.ErrorCode).HasMaxLength(50);
            builder.Property(p => p.Message).HasMaxLength(4000);
            builder.Property(p => p.RequestId).HasMaxLength(500);
            builder.Property(p => p.BlockLetterNumber).HasMaxLength(50);
            builder.Property(p => p.LetterCause).HasMaxLength(500);
            builder.Property(p => p.BlockTypes).HasMaxLength(500);
            builder.Property(p => p.BlockOrUnBlockLetterId).HasMaxLength(500);
            builder.Property(p => p.Port).HasMaxLength(10);
            builder.Property(p => p.EndPointAddress).HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasMaxLength(25);
            builder.Property(p => p.DepositTraceNumber).HasMaxLength(50);
            builder.Property(p => p.WithdrawTraceNumber).HasMaxLength(50);
            builder.Property(p => p.Password).HasMaxLength(100);
            builder.Property(p => p.TraceNumber).HasMaxLength(50);
            builder.Property(p=>p.BlockedAmount).IsRequired(false);

            #endregion

        }
    }
}
