

using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using BTM.Domain.TaxPayerTransactions;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration.TaxPayer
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

            builder.ToTable("TAXPAYERBANKREQUESTTRANSACTIONS");
            builder.Property(p => p.TransactionId).HasColumnType("VARCHAR2").HasMaxLength(450);
            builder.Property(p => p.Message).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.RequestId).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.EndPointAddress).HasColumnType("VARCHAR2").HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasColumnType("VARCHAR2").HasMaxLength(25);
            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.BaseDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.CreateDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.NotificationDate).HasColumnType("VARCHAR2").HasMaxLength(30);
            builder.Property(p => p.DueDate).HasColumnType("VARCHAR2").HasMaxLength(30);
           

        }
    }
}
