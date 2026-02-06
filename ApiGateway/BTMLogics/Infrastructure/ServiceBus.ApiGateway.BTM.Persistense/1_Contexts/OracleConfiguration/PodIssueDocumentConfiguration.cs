using BTM.Domain.PodIssueDocumentTransaction;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration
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

            builder.ToTable("PODISSUEDOCUMENTTRANSACTION");
            builder.Property(p => p.TransactionId).HasColumnType("VARCHAR2").HasMaxLength(450);
            builder.Property(p => p.Message).HasColumnType("VARCHAR2").HasMaxLength(4000);
            builder.Property(p => p.RequestId).HasColumnType("VARCHAR2").HasMaxLength(500);
            builder.Property(p => p.EndPointAddress).HasColumnType("VARCHAR2").HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasColumnType("VARCHAR2").HasMaxLength(25);
            builder.Property(p => p.CurrencyCode).HasColumnType("VARCHAR2").HasMaxLength(25);
            builder.Property(p => p.SourceDepositNumber).HasColumnType("VARCHAR2").HasMaxLength(250).IsRequired();
            builder.Property(p => p.WorkingDate).HasColumnType("VARCHAR2").HasMaxLength(50).IsRequired();
            builder.Property(p => p.MerchantBankId).HasColumnType("VARCHAR2").HasMaxLength(50);
            builder.Property(p => p.BranchCode).HasColumnType("NUMBER(10)");
            builder.Property(p => p.ReferenceNumber).HasColumnType("VARCHAR2").HasMaxLength(50);
            builder.Property(p => p.IssuanceDate).HasColumnType("VARCHAR2").HasMaxLength(50);
            builder.Property(p => p.TransactionNumber).HasColumnType("VARCHAR2").HasMaxLength(250);
            builder.Property(p => p.ErrorCode).HasColumnType("VARCHAR2").HasMaxLength(50);
            builder.Property(p => p.Amount).HasColumnType("NUMBER(18,2)");
            builder.Property(p => p.TransactionTypeCodes).HasColumnType("NUMBER(10)");
            builder.Property(p => p.DestTransactionTypeCodes).HasColumnType("NUMBER(10)");
            builder.Property(p => p.Description).HasColumnType("VARCHAR2").HasMaxLength(500).IsRequired();
            builder.Property(p => p.SourceDocumentItemDescription).HasColumnType("VARCHAR2").HasMaxLength(500).IsRequired();
            builder.Property(p => p.DestinationDocumentItemDescription).HasColumnType("VARCHAR2").HasMaxLength(500).IsRequired();
            builder.Property(p => p.LocalTransactionDate).HasColumnType("VARCHAR2").HasMaxLength(50);
            builder.Property(p => p.LocalTransactionTime).HasColumnType("VARCHAR2").HasMaxLength(50);
            builder.Property(p => p.CardNumber).HasColumnType("VARCHAR2").HasMaxLength(50);
            builder.Property(p => p.DestinationDepositNumber).HasColumnType("VARCHAR2").HasMaxLength(50).IsRequired();
            builder.Property(p => p.Terminal).HasColumnType("VARCHAR2").HasMaxLength(50);
            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.BaseDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.CreateDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.IssueDocumentTransactionType).HasColumnType("NUMBER(10)");
        }
    }
}
