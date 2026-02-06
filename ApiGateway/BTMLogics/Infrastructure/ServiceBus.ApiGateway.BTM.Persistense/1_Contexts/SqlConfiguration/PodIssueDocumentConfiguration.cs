using BTM.Domain.PodIssueDocumentTransaction;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
{
    public class PodIssueDocumentConfiguration : IEntityTypeConfiguration<PodIssueDocumentTransaction>
    {
        public void Configure(EntityTypeBuilder<PodIssueDocumentTransaction> builder)
        {
            builder
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_PodIssueDocumentConfiguration_TransactionId");

            builder
               .HasIndex(a => new { a.CreateDateTime })
               .HasName("IX_PodIssueDocumentConfiguration_CreateDateTime");

            builder
               .HasIndex(a => new { a.InsertDate })
               .HasName("IX_PodIssueDocumentConfiguration_InsertDate");

            builder
               .HasIndex(a => new { a.RequestId })
               .HasName("IX_PodIssueDocumentConfiguration_RequestId");

            builder
               .HasIndex(a => new { a.BaseDateTime })
               .HasName("IX_PodIssueDocumentConfiguration_BaseDateTime");

            builder
               .HasIndex(a => new { a.TransactionType })
               .HasName("IX_PodIssueDocumentConfiguration_TransactionType");

            builder
               .HasIndex(a => new { a.RsCode })
               .HasName("IX_PodIssueDocumentConfiguration_RsCode");

            builder
               .HasIndex(a => new { a.SourceDepositNumber })
               .HasName("IX_PodIssueDocumentConfiguration_SourceDepositNumber");

            builder
                .HasIndex(a => new { a.DestinationDepositNumber })
                .HasName("IX_PodIssueDocumentConfiguration_DestinationDepositNumber");

            builder
                .HasIndex(a => new { a.ReferenceNumber })
                .HasName("IX_PodIssueDocumentConfiguration_ReferenceNumber");

            builder.Property(p => p.TransactionId).HasMaxLength(450);
            builder.Property(p => p.Message).HasMaxLength(4000);
            builder.Property(p => p.RequestId).HasMaxLength(500);
            builder.Property(p => p.EndPointAddress).HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasMaxLength(25);
            builder.Property(p => p.CurrencyCode).HasMaxLength(25);
            builder.Property(p => p.SourceDepositNumber).HasMaxLength(250).IsRequired();
            builder.Property(p => p.WorkingDate).HasMaxLength(50).IsRequired();
            builder.Property(p => p.MerchantBankId).HasMaxLength(50);
            builder.Property(p => p.BranchCode);
            builder.Property(p => p.ReferenceNumber).HasMaxLength(50);
            builder.Property(p => p.IssuanceDate).HasMaxLength(50);
            builder.Property(p => p.TransactionNumber).HasMaxLength(250);
            builder.Property(p => p.ErrorCode).HasMaxLength(50);
            builder.Property(p => p.Amount);
            builder.Property(p => p.TransactionTypeCodes);
            builder.Property(p => p.DestTransactionTypeCodes);
            builder.Property(p => p.Description).HasMaxLength(500).IsRequired();
            builder.Property(p => p.SourceDocumentItemDescription).HasMaxLength(500).IsRequired();
            builder.Property(p => p.DestinationDocumentItemDescription).HasMaxLength(500).IsRequired();
            builder.Property(p => p.LocalTransactionDate).HasMaxLength(50);
            builder.Property(p => p.LocalTransactionTime).HasMaxLength(50);
            builder.Property(p => p.CardNumber).HasMaxLength(50);
            builder.Property(p => p.DestinationDepositNumber).HasMaxLength(50).IsRequired();
            builder.Property(p => p.Terminal).HasMaxLength(50);
            builder.Property(p => p.IssueDocumentTransactionType);
        }
    }
}
