using BTM.Domain.CashInChequeTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
{
    public class CashInChequeConfiguration : IEntityTypeConfiguration<CashInChequeTransaction>
    {
        public void Configure(EntityTypeBuilder<CashInChequeTransaction> builder)
        {
            builder
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_CashInCheque_TransactionId");

            builder
                .HasIndex(a => new { a.TransactionType })
                .HasName("IX_CashInCheque_TransactionType");

            builder
                .HasIndex(a => new { a.IsSuccess })
                .HasName("IX_CashInCheque_IsSuccess");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_CashInCheque_InsertDate");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_CashInCheque_RequestId");

            builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasName("IX_CashInCheque_BaseDateTime");

            builder
                .HasIndex(a => new { a.ReferenceNumber })
                .HasName("IX_CashInCheque_ReferenceNumber");

            builder
                .HasIndex(a => new { a.ErrorCode })
                .HasName("IX_CashInCheque_ErrorCode");

            builder
                .HasIndex(a => new { a.SourceIban })
                .HasName("IX_CashInCheque_SourceIban");

            builder
                .HasIndex(a => new { a.DestinationIban })
                .HasName("IX_CashInCheque_DestinationIban");

            builder
                .HasIndex(a => new { a.CashType })
                .HasName("IX_CashInCheque_CashType");

            builder.Property(p => p.TransactionId).HasMaxLength(450);
            builder.Property(p => p.Amount);
            builder.Property(p => p.DestinationIban).HasMaxLength(100);
            builder.Property(p => p.SourceIban).HasMaxLength(100);
            builder.Property(p => p.SayadId).HasMaxLength(100);
            builder.Property(p => p.ReferenceNumber).HasMaxLength(100);
            builder.Property(p => p.ErrorCode).HasMaxLength(50);
            builder.Property(p => p.Message).HasMaxLength(4000);
            builder.Property(p => p.RequestId).HasMaxLength(500);
            builder.Property(p => p.EndPointAddress).HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasMaxLength(25);
            builder.Property(p => p.IsSuccess).IsRequired(true);
            builder.Property(p => p.TransactionType).IsRequired(true);
            builder.Property(p => p.RsCode).IsRequired(true);
            builder.Property(p => p.CreateDateTime).IsRequired(true);
            builder.Property(p => p.BaseDateTime).IsRequired(false);
            builder.Property(p => p.FlowIndex).IsRequired(true);
            builder.Property(p => p.InsertDate).IsRequired(true);
            builder.Property(p => p.RequestZone).IsRequired(false);
            builder.Property(p => p.CashType).IsRequired(false).HasMaxLength(100);
        }
    }
}