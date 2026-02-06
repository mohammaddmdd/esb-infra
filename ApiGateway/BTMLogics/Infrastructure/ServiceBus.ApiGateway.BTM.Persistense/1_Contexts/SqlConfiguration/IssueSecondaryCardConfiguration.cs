using BTM.Domain.IssueSecondaryCards;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
{
    public class IssueSecondaryCardConfiguration : IEntityTypeConfiguration<IssueSecondaryCard>
    {
        public void Configure(EntityTypeBuilder<IssueSecondaryCard> builder)
        {

            #region IssueSecondCardTransaction

            builder
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_IssueSecondaryCard_TransactionId");

            builder
                .HasIndex(a => new { a.TransactionType })
                .HasName("IX_IssueSecondaryCard_TransactionType");

            builder
                .HasIndex(a => new { a.IsSuccess })
                .HasName("IX_IssueSecondaryCard_IsSuccess");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_IssueSecondaryCard_InsertDate");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_IssueSecondaryCard_RequestId");

            builder
                .HasIndex(a => new { a.CardNumber })
                .HasName("IX_IssueSecondaryCard_CardNumber");

            builder
                .HasIndex(a => new { a.DepositNumber })
                .HasName("IX_IssueSecondaryCard_DepositNumber");

            builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasName("IX_IssueSecondaryCard_BaseDateTime");

            builder.Property(p => p.TransactionId).HasMaxLength(450);
            builder.Property(p => p.Message).HasMaxLength(4000);
            builder.Property(p => p.PersianName).HasMaxLength(300);
            builder.Property(p => p.EnglishName).HasMaxLength(300);
            builder.Property(p => p.IssueDate).HasMaxLength(50);
            builder.Property(p => p.ExpireDate).HasMaxLength(50);
            builder.Property(p => p.CustomerNumber).HasMaxLength(50);
            builder.Property(p => p.NationalId).HasMaxLength(20);
            builder.Property(p => p.CardNumber).HasMaxLength(20);
            builder.Property(p => p.BranchCode).HasMaxLength(20);
            builder.Property(p => p.BranchName).HasMaxLength(100);
            builder.Property(p => p.CardGroupName).HasMaxLength(100);
            builder.Property(p => p.DocNumbers).HasMaxLength(450);
            builder.Property(p => p.DepositNumber).HasMaxLength(50);
            builder.Property(p => p.Crmno).HasMaxLength(50);
            builder.Property(p => p.MaknaCode).HasMaxLength(50);
            builder.Property(p => p.RequestId).HasMaxLength(500);
            builder.Property(p => p.EndPointAddress).HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasMaxLength(25);


            #endregion

        }
    }
}
