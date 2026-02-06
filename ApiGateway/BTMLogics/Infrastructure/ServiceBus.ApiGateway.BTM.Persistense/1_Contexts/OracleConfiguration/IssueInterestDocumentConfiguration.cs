using BTM.Domain.IssueInterestDocumentTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration
{
    public class IssueInterestDocumentConfiguration : IEntityTypeConfiguration<IssueInterestDocumentTransaction>
    {
        public void Configure(EntityTypeBuilder<IssueInterestDocumentTransaction> builder)
        {
            builder
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_IssueInterestDocTrx_TransactionId");

            builder
               .HasIndex(a => new { a.IsSuccess })
               .HasName("IX_IssueInterestDocTrx_IsSuccess");

            builder
               .HasIndex(a => new { a.CreateDateTime })
               .HasName("IX_IssueInterestDocTrx_CreateDateTime");

            builder
               .HasIndex(a => new { a.InsertDate })
               .HasName("IX_IssueInterestDocTrx_InsertDate");

            builder
               .HasIndex(a => new { a.RequestId })
               .HasName("IX_IssueInterestDocTrx_RequestId");

            builder
               .HasIndex(a => new { a.BaseDateTime })
               .HasName("IX_IssueInterestDocTrx_BaseDateTime");

            builder
               .HasIndex(a => new { a.TransactionType })
               .HasName("IX_IssueInterestDocTrx_TransactionType");

            builder
               .HasIndex(a => new { a.RsCode })
               .HasName("IX_IssueInterestDocTrx_RsCode");

            builder.ToTable("ISSUEINTERESTDOCTRANSACTIONS");
            builder.Property(p => p.TransactionId).HasColumnType("VARCHAR2").HasMaxLength(450);
            builder.Property(p => p.Message).HasColumnType("VARCHAR2").HasMaxLength(4000);
            builder.Property(p => p.RequestId).HasColumnType("VARCHAR2").HasMaxLength(500);
            builder.Property(p => p.EndPointAddress).HasColumnType("VARCHAR2").HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasColumnType("VARCHAR2").HasMaxLength(25);
            builder.Property(p => p.ErrorCode).HasColumnType("VARCHAR2").HasMaxLength(50);
            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.BaseDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.CreateDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.ReferenceNumber).HasColumnType("VARCHAR2").HasMaxLength(50);
            builder.Property(p => p.Amount).HasColumnType("NUMBER(18,2)");
            builder.Property(p => p.SourceDepositNumber).HasColumnType("VARCHAR2").HasMaxLength(100);
            builder.Property(p => p.DestinationDepositNumber).HasColumnType("VARCHAR2").HasMaxLength(100);
            builder.Property(p => p.IssueInterestTransactionType).HasColumnType("VARCHAR2").HasMaxLength(100);
            builder.Property(p => p.DetailType).HasColumnType("VARCHAR2").IsRequired(false).HasMaxLength(100);
        }
    }
}