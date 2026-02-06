using BTM.Domain.SatnaB2BTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
{
    public class SatnaB2BTransactionConfiguration : IEntityTypeConfiguration<SatnaB2BTransaction>
    {
        public void Configure(EntityTypeBuilder<SatnaB2BTransaction> builder)
        {
            #region SatnaB2BTransaction

            builder
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_SatnaB2BTransactions_TransactionId");

            builder
                .HasIndex(a => new { a.TransactionType })
                .HasName("IX_SatnaB2BTransactions_TransactionType");

            builder
                .HasIndex(a => new { a.IsSuccess })
                .HasName("IX_SatnaB2BTransactions_IsSuccess");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_CSatnaB2BTransactions_InsertDate");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_SatnaB2BTransactions_RequestId");

            builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasName("IX_SatnaB2BTransactions_BaseDateTime");

            builder.Property(p => p.TransactionId).HasMaxLength(450);
            builder.Property(p => p.Message).HasMaxLength(4000);
            builder.Property(p => p.RequestId).HasMaxLength(500);
            builder.Property(p => p.Amount).HasMaxLength(50);
            builder.Property(p => p.MoneySourceAccount).HasMaxLength(50);
            builder.Property(p => p.DestBankCode).HasMaxLength(50);
            builder.Property(p => p.ReferenceNumber).HasMaxLength(500);
            builder.Property(p => p.TransactionNumber).HasMaxLength(500);
            builder.Property(p => p.TransactionCode).HasMaxLength(500);
            builder.Property(p => p.Branch).HasMaxLength(20);
            builder.Property(p => p.EndPointAddress).HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasMaxLength(25);

            #endregion

        }
    }
}
