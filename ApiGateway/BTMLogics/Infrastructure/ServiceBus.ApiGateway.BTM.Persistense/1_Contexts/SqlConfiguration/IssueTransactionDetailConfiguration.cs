using BTM.Domain.IssueTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
{
    public class IssueTransactionDetailConfiguration : IEntityTypeConfiguration<IssueTransactionDetail>
    {
        public void Configure(EntityTypeBuilder<IssueTransactionDetail> builder)
        {
            #region IssuTransactionDetails   
            
            builder.Property(p => p.IsDeptor).IsRequired();
            builder.Property(p => p.AccountNumber).HasMaxLength(50);
            builder.Property(p => p.BranchCode).HasMaxLength(50);
            builder.Property(p => p.Comment).HasMaxLength(4000);
            builder.Property(p => p.DocumentItemType).HasMaxLength(50);
            builder.Property(p => p.BillNumber).HasMaxLength(50);

            builder
                .HasKey(e => e.Id)
                .HasName("PK_IssueTransactionDetail");

            builder
              .HasOne(p => p.IssueTransaction)
              .WithMany(b => b.IssueTransactionDetails);

            builder
                .HasIndex(a => new { a.AccountNumber })
                .HasName("IX_IssueTransactionDetail_AccountNumber");

            builder
                .HasIndex(a => new { a.BranchCode })
                .HasName("IX_IssueTransactionDetail_BranchCode");

            builder
                 .HasIndex(a => new { a.DocumentItemType })
                 .HasName("IX_IssueTransactionDetail_DocumentItemType");

            builder
                .HasIndex(a => new { a.IssueTransactionId })
                .HasName("IX_IssueTransactionDetail_IssueTransactionId");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_IssueTransactionDetail_InsertDate");

            builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasName("IX_IssueTransactionDetail_BaseDateTime");

            #endregion

        }
    }
}
