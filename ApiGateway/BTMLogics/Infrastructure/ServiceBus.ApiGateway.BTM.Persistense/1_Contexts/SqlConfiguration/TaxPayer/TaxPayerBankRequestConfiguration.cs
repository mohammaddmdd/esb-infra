

using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using BTM.Domain.TaxPayerTransactions;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration.TaxPayer
{
    internal class TaxPayerBankRequestConfiguration : IEntityTypeConfiguration<TaxPayerBankRequestTransaction>
    {
        public void Configure(EntityTypeBuilder<TaxPayerBankRequestTransaction> builder)
        {
           
            builder
                .HasIndex(a => new { a.TransactionId })
                .HasDatabaseName("IX_TaxPayerBankRequestTransaction_TransactionId");

            builder
                .HasIndex(a => new { a.IsSuccess })
                .HasDatabaseName("IX_TaxPayerBankRequestTransaction_IsSuccess");

            builder
                .HasIndex(a => new { a.CreateDateTime })
                .HasDatabaseName("IX_TaxPayerBankRequestTransaction_CreateDateTime");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasDatabaseName("IX_TaxPayerBankRequestTransaction_InsertDate");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasDatabaseName("IX_TaxPayerBankRequestTransaction_RequestId");

            builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasDatabaseName("IX_TaxPayerBankRequestTransaction_BaseDateTime");

            builder
                .HasIndex(a => new { a.TransactionType })
                .HasDatabaseName("IX_TaxPayerBankRequestTransaction_TransactionType");

            builder
                .HasIndex(a => new { a.RsCode })
                .HasDatabaseName("IX_TaxPayerBankRequestTransaction_RsCode");

            builder.Property(p => p.TransactionId).HasMaxLength(450);
            builder.Property(p => p.Message).HasMaxLength(4000);
            builder.Property(p => p.RequestId).HasMaxLength(500);
            builder.Property(p => p.EndPointAddress).HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasMaxLength(25);
            builder.Property(p => p.NotificationDate).HasMaxLength(30);
            builder.Property(p => p.DueDate).HasMaxLength(30);
         
        }
    }
}
