using BTM.Domain.CurrencyExchangeRequestAndGetResponseTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
{
    public class CurrencyExchangeTransactionConfiguration : IEntityTypeConfiguration<CurrencyExchangeTransaction>
    {
        public void Configure(EntityTypeBuilder<CurrencyExchangeTransaction> builder)
        {
            #region CurrencyExchangeRequestAndGetResponseTransaction

            builder
                .HasIndex(a => new { a.TransactionId })
                .HasDatabaseName("IX_CurrencyExchangeTransaction_TransactionId");

            builder
               .HasIndex(a => new { a.IsSuccess })
               .HasDatabaseName("IX_CurrencyExchangeTransaction_IsSuccess");

            builder
               .HasIndex(a => new { a.CreateDateTime })
               .HasDatabaseName("IX_CurrencyExchangeTransaction_CreateDateTime");

            builder
               .HasIndex(a => new { a.InsertDate })
               .HasDatabaseName("IX_CurrencyExchangeTransaction_InsertDate");

            builder
               .HasIndex(a => new { a.RequestId })
               .HasDatabaseName("IX_CurrencyExchangeTransaction_RequestId");

            builder
               .HasIndex(a => new { a.BaseDateTime })
               .HasDatabaseName("IX_CurrencyExchangeTransaction_BaseDateTime");

            builder
               .HasIndex(a => new { a.TransactionType })
               .HasDatabaseName("IX_CurrencyExchangeTransaction_TransactionType");

            builder
               .HasIndex(a => new { a.RsCode })
               .HasDatabaseName("IX_CurrencyExchangeTransaction_RsCode");

            builder.Property(p => p.TransactionId).HasMaxLength(450);
            builder.Property(p => p.Message).HasMaxLength(4000);
            builder.Property(p => p.RequestId).HasMaxLength(500);
            builder.Property(p => p.ExchangeType).HasMaxLength(300);
            builder.Property(p => p.ReceivedExchangeRate).HasMaxLength(300);
            builder.Property(p => p.PaymentExchangeRate).HasMaxLength(300);
            builder.Property(p => p.ReceivedCurrencyAmount).HasMaxLength(300);
            builder.Property(p => p.PaymentCurrencyAmount).HasMaxLength(300);
            builder.Property(p => p.SourceReceivedType).HasMaxLength(300);
            builder.Property(p => p.SourcePaymentType).HasMaxLength(300);
            builder.Property(p => p.SourceReceivedNumber).HasMaxLength(300);
            builder.Property(p => p.SourcePaymentNumber).HasMaxLength(300);
            builder.Property(p => p.BranchCode).HasMaxLength(20);
            builder.Property(p => p.TransactionCode).HasMaxLength(500);
            builder.Property(p => p.ErrorCode).HasMaxLength(50);
            builder.Property(p => p.EndPointAddress).HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasMaxLength(25);

            #endregion
        }
    }
}
