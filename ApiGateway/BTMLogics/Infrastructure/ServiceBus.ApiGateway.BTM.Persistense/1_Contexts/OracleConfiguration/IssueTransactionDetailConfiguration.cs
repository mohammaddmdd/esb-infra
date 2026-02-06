using BTM.Domain.IssueTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration
{
    public class IssueTransactionDetailConfiguration : IEntityTypeConfiguration<IssueTransactionDetail>
    {
        public void Configure(EntityTypeBuilder<IssueTransactionDetail> builder)
        {
            #region IssuTransactionDetails 
            
            builder.ToTable("ISSUETRANSACTIONDETAILS");
            builder.Property(p => p.IsDeptor).IsRequired();
            builder.Property(p => p.AccountNumber).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.BranchCode).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.Comment).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.DocumentItemType).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.BillNumber).HasColumnType("VARCHAR2").HasMaxLength(2000).IsUnicode();
            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.BaseDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);

            builder
                .HasKey(e => e.Id)
                .HasName("PK_IssueTransactionDetail");

            builder
              .HasOne(p => p.IssueTransaction)
              .WithMany(b => b.IssueTransactionDetails);

            builder
                .HasIndex(a => new { a.AccountNumber })
                .HasDatabaseName("IX_IssueTransactionDetail_AccountNumber");

            builder
                .HasIndex(a => new { a.BranchCode })
                .HasDatabaseName("IX_IssueTransactionDetail_BranchCode");

            builder
                 .HasIndex(a => new { a.DocumentItemType })
                 .HasDatabaseName("IX_IssueTransactionDetail_DocumentItemType");

            builder
                .HasIndex(a => new { a.IssueTransactionId })
                .HasDatabaseName("IX_IssueTransactionDetail_IssueTransactionId");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasDatabaseName("IX_IssueTransactionDetail_InsertDate");

            builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasDatabaseName("IX_IssueTransactionDetail_BaseDateTime");
            #endregion

        }
    }
}
