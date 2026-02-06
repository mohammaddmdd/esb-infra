using BTM.Domain.CurrencyExchangeRequestAndGetResponseTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration
{
    public class CurrencyExchangeTransactionConfiguration : IEntityTypeConfiguration<CurrencyExchangeTransaction>
    {
        public void Configure(EntityTypeBuilder<CurrencyExchangeTransaction> builder)
        {
            #region CurrencyExchangeRequestAndGetResponseTransaction

            builder
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_CurrencyExchangeTransaction_TransactionId");

            builder
               .HasIndex(a => new { a.IsSuccess })
               .HasName("IX_CurrencyExchangeTransaction_IsSuccess");

            builder
               .HasIndex(a => new { a.CreateDateTime })
               .HasName("IX_CurrencyExchangeTransaction_CreateDateTime");

            builder
               .HasIndex(a => new { a.InsertDate })
               .HasName("IX_CurrencyExchangeTransaction_InsertDate");

            builder
               .HasIndex(a => new { a.RequestId })
               .HasName("IX_CurrencyExchangeTransaction_RequestId");

            builder
               .HasIndex(a => new { a.BaseDateTime })
               .HasName("IX_CurrencyExchangeTransaction_BaseDateTime");

            builder
               .HasIndex(a => new { a.TransactionType })
               .HasName("IX_CurrencyExchangeTransaction_TransactionType");

            builder
               .HasIndex(a => new { a.RsCode })
               .HasName("IX_CurrencyExchangeTransaction_RsCode");

            builder.ToTable("CURRENCYEXCHANGETRANSACTIONS");
            builder.Property(p => p.TransactionId).HasColumnType("VARCHAR2").HasMaxLength(450);
            builder.Property(p => p.Message).HasColumnType("NCLOB");
            builder.Property(p => p.RequestId).HasColumnType("VARCHAR2").HasMaxLength(500);
            builder.Property(p => p.ExchangeType).HasColumnType("VARCHAR2").HasMaxLength(300);
            builder.Property(p => p.ReceivedExchangeRate).HasColumnType("VARCHAR2").HasMaxLength(300);
            builder.Property(p => p.PaymentExchangeRate).HasColumnType("VARCHAR2").HasMaxLength(300);
            builder.Property(p => p.ReceivedCurrencyAmount).HasColumnType("VARCHAR2").HasMaxLength(300);
            builder.Property(p => p.PaymentCurrencyAmount).HasColumnType("VARCHAR2").HasMaxLength(300);
            builder.Property(p => p.SourceReceivedType).HasColumnType("VARCHAR2").HasMaxLength(300);
            builder.Property(p => p.SourcePaymentType).HasColumnType("VARCHAR2").HasMaxLength(300);
            builder.Property(p => p.SourceReceivedNumber).HasColumnType("VARCHAR2").HasMaxLength(300);
            builder.Property(p => p.SourcePaymentNumber).HasColumnType("VARCHAR2").HasMaxLength(300);
            builder.Property(p => p.BranchCode).HasColumnType("VARCHAR2").HasMaxLength(20);
            builder.Property(p => p.TransactionCode).HasColumnType("VARCHAR2").HasMaxLength(500);
            builder.Property(p => p.ErrorCode).HasColumnType("VARCHAR2").HasMaxLength(50);
            builder.Property(p => p.DestinationZone).HasColumnType("VARCHAR2").HasMaxLength(25);
            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.BaseDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.CreateDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.EndPointAddress).HasColumnType("VARCHAR2").HasMaxLength(250);
            builder.Property(p => p.MetaData).HasColumnType("NCLOB");

            #endregion
        }
    }
}
