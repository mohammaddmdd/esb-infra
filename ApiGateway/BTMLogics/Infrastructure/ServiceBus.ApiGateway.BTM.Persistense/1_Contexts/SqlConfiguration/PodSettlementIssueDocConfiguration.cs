using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BTM.Domain.PodSettlementIssueDocTransactions;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
{
    public class PodSettlementIssueDocConfiguration : IEntityTypeConfiguration<PodSettlementIssueDocTransaction>
    {
        public void Configure(EntityTypeBuilder<PodSettlementIssueDocTransaction> builder)
        {
            builder
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_PodSettlementIssueDocTransaction_TransactionId");

            builder
               .HasIndex(a => new { a.IsSuccess })
               .HasName("IX_PodSettlementIssueDocTransaction_IsSuccess");

            builder
               .HasIndex(a => new { a.CreateDateTime })
               .HasName("IX_PodSettlementIssueDocTransaction_CreateDateTime");

            builder
               .HasIndex(a => new { a.InsertDate })
               .HasName("IX_PodSettlementIssueDocTransaction_InsertDate");

            builder
               .HasIndex(a => new { a.RequestId })
               .HasName("IX_PodSettlementIssueDocTransaction_RequestId");

            builder
               .HasIndex(a => new { a.BaseDateTime })
               .HasName("IX_PodSettlementIssueDocTransaction_BaseDateTime");

            builder
               .HasIndex(a => new { a.TransactionType })
               .HasName("IX_PodSettlementIssueDocTransaction_TransactionType");

            builder
               .HasIndex(a => new { a.RsCode })
               .HasName("IX_PodSettlementIssueDocTransaction_RsCode");

            builder
               .HasIndex(a => new { a.UserId })
               .HasName("IX_PodSettlementIssueDocTransaction_UserId");

            builder
               .HasIndex(a => new { a.SourceToolId })
               .HasName("IX_PodSettlementIssueDocTransaction_SourceToolId");

            builder
               .HasIndex(a => new { a.DestinationToolId })
               .HasName("IX_PodSettlementIssueDocTransaction_DestinationToolId");

            builder
               .HasIndex(a => new { a.PodSettlementType })
               .HasName("IX_PodSettlementIssueDocTransaction_PodSettlementType");

            builder
                .HasIndex(a => new { a.InsertType })
                .HasName("IX_PodSettlementIssueDocTransaction_InsertType");

            builder.Property(p => p.TransactionId).HasMaxLength(450);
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
            builder.Property(p => p.PodSettlementType).IsRequired(false).HasMaxLength(100);
            builder.Property(p => p.InsertType).IsRequired(false).HasMaxLength(100);
            builder.Property(p => p.DetailType).IsRequired(false).HasMaxLength(100);
            builder.Property(p => p.OriginalTransactionId).HasMaxLength(450);
            builder.Property(p => p.EndToEndId).HasMaxLength(450);

        }
    }
}