using BTM.Domain.PayaSatnaAsyncTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
{
    internal class PayaSatnaAsyncTransactionConfiguration : IEntityTypeConfiguration<PayaSatnaAsyncTransaction>
    {
        public void Configure(EntityTypeBuilder<PayaSatnaAsyncTransaction> builder)
        {

            #region PayaTransaction

            builder
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_PayaSatnaAsyncTransaction_TransactionId");

            builder
                .HasIndex(a => new { a.TransactionType })
                .HasName("IX_PayaSatnaAsyncTransaction_TransactionType");

            builder
                .HasIndex(a => new { a.IsSuccess })
                .HasName("IX_PayaSatnaAsyncTransaction_IsSuccess");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_PayaSatnaAsyncTransaction_InsertDate");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_PayaSatnaAsyncTransaction_RequestId");

            builder
                .HasIndex(a => new { a.DestinationIBAN })
                .HasName("IX_PayaSatnaAsyncTransaction_DestinationIBAN")
                .HasFilter("[DestinationIBAN] IS NOT NULL");

            builder.Property(p => p.TransactionId).HasMaxLength(450);
            builder.Property(p => p.EndToEndId).HasMaxLength(500);
            builder.Property(p => p.CustomerNumber).HasMaxLength(50);
            builder.Property(p => p.DestinationIBAN).HasMaxLength(50);
            builder.Property(p => p.NationalCode).HasMaxLength(20);
            builder.Property(p => p.Amount).HasMaxLength(50);
            builder.Property(p => p.SourceDepositNumber).HasMaxLength(50);
            builder.Property(p => p.TransactionDate).HasMaxLength(25);
            builder.Property(p => p.IsAutoVerify).HasMaxLength(20);
            builder.Property(p => p.ReceiverFullName).HasMaxLength(250);
            builder.Property(p => p.Description).HasMaxLength(500);
            builder.Property(p => p.TransactionBillNumber).HasMaxLength(250);
            builder.Property(p => p.Message).HasMaxLength(4000);
            builder.Property(p => p.RequestId).HasMaxLength(500);
            builder.Property(p => p.EndPointAddress).HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasMaxLength(25);
            builder.Property(p => p.ErrorCode).HasMaxLength(50);
            #endregion
        }
    }
}

