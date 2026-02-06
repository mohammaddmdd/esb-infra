using BTM.Domain.CompleteSettlementTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
{
    public class CompleteSettlementConfiguration : IEntityTypeConfiguration<CompleteSettlementTransaction>
    {
        public void Configure(EntityTypeBuilder<CompleteSettlementTransaction> builder)
        {
            builder
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_CompleteSettlementTransaction_TransactionId");

            builder
               .HasIndex(a => new { a.IsSuccess })
               .HasName("IX_CompleteSettlementTransaction_IsSuccess");

            builder
               .HasIndex(a => new { a.CreateDateTime })
               .HasName("IX_CompleteSettlementTransaction_CreateDateTime");

            builder
               .HasIndex(a => new { a.InsertDate })
               .HasName("IX_CompleteSettlementTransaction_InsertDate");

            builder
               .HasIndex(a => new { a.RequestId })
               .HasName("IX_CompleteSettlementTransaction_RequestId");

            builder
               .HasIndex(a => new { a.BaseDateTime })
               .HasName("IX_CompleteSettlementTransaction_BaseDateTime");

            builder
               .HasIndex(a => new { a.TransactionType })
               .HasName("IX_CompleteSettlementTransaction_TransactionType");

            builder
               .HasIndex(a => new { a.RsCode })
               .HasName("IX_CompleteSettlementTransaction_RsCode");

            builder
               .HasIndex(a => new { a.UserId })
               .HasName("IX_CompleteSettlementTransaction_UserId");

            builder
               .HasIndex(a => new { a.SourceToolId })
               .HasName("IX_CompleteSettlementTransaction_SourceToolId");

            builder
               .HasIndex(a => new { a.DestinationToolId })
               .HasName("IX_CompleteSettlementTransaction_DestinationToolId");

            builder
               .HasIndex(a => new { a.BranchCode })
               .HasName("IX_CompleteSettlementTransaction_BranchCode");

            builder
               .HasIndex(a => new { a.SettlementType })
               .HasName("IX_CompleteSettlementTransaction_SettlementType");

            builder.Property(p => p.TransactionId).HasMaxLength(450);
            builder.Property(p => p.BranchCode).HasMaxLength(150);
            builder.Property(p => p.Message).HasMaxLength(4000);
            builder.Property(p => p.RequestId).HasMaxLength(500);
            builder.Property(p => p.EndPointAddress).HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasMaxLength(25);
            builder.Property(p => p.UserId).HasMaxLength(250);
            builder.Property(p => p.SourceToolId).HasMaxLength(250);
            builder.Property(p => p.DestinationToolId).HasMaxLength(250);
            builder.Property(p => p.ToolCode).HasMaxLength(250);
            builder.Property(p => p.PaymentId).HasMaxLength(250);
            builder.Property(p => p.ReferenceNumber).HasMaxLength(50);
            builder.Property(p => p.SettlementStatus).HasMaxLength(50).HasDefaultValue(string.Empty);
            builder.Property(p => p.ErrorCode).HasMaxLength(50);
            builder.Property(p => p.SettlementType).IsRequired(false).HasMaxLength(100);
            builder.Property(p => p.DetailType).IsRequired(false).HasMaxLength(100);

        }
    }
}