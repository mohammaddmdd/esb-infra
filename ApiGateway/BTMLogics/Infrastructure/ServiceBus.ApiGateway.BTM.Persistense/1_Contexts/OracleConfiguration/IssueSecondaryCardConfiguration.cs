using BTM.Domain.IssueSecondaryCards;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration
{
    public class IssueSecondaryCardConfiguration : IEntityTypeConfiguration<IssueSecondaryCard>
    {
        public void Configure(EntityTypeBuilder<IssueSecondaryCard> builder)
        {

            #region IssueSecondCardTransaction

            builder
                .HasIndex(a => new { a.TransactionId })
                .HasDatabaseName("IX_IssueSecondaryCard_TransactionId");

            builder
                .HasIndex(a => new { a.TransactionType })
                .HasDatabaseName("IX_IssueSecondaryCard_TransactionType");

            builder
                .HasIndex(a => new { a.IsSuccess })
                .HasDatabaseName("IX_IssueSecondaryCard_IsSuccess");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasDatabaseName("IX_IssueSecondaryCard_InsertDate");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasDatabaseName("IX_IssueSecondaryCard_RequestId");

            builder
                .HasIndex(a => new { a.CardNumber })
                .HasDatabaseName("IX_IssueSecondaryCard_CardNumber");

            builder
                .HasIndex(a => new { a.DepositNumber })
                .HasDatabaseName("IX_IssueSecondaryCard_DepositNumber");

            builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasDatabaseName("IX_IssueSecondaryCard_BaseDateTime");

            builder.ToTable("ISSUESECONDARYCARDTRANSACTIONS");
            builder.Property(p => p.TransactionId).HasColumnType("VARCHAR2").HasMaxLength(450);
            builder.Property(p => p.Message).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.PersianName).HasColumnType("VARCHAR2").HasMaxLength(300).IsUnicode();
            builder.Property(p => p.EnglishName).HasColumnType("VARCHAR2").HasMaxLength(300).IsUnicode();
            builder.Property(p => p.IssueDate).HasColumnType("VARCHAR2")    .HasMaxLength(50).IsUnicode();
            builder.Property(p => p.ExpireDate).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.CustomerNumber).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.NationalId).HasColumnType("VARCHAR2").HasMaxLength(20).IsUnicode();
            builder.Property(p => p.CardNumber).HasColumnType("VARCHAR2").HasMaxLength(20).IsUnicode();
            builder.Property(p => p.BranchCode).HasColumnType("VARCHAR2").HasMaxLength(20).IsUnicode();
            builder.Property(p => p.BranchName).HasColumnType("VARCHAR2").HasMaxLength(100).IsUnicode();
            builder.Property(p => p.CardGroupName).HasColumnType("VARCHAR2").HasMaxLength(100).IsUnicode();
            builder.Property(p => p.DocNumbers).HasColumnType("VARCHAR2").HasMaxLength(450).IsUnicode();
            builder.Property(p => p.DepositNumber).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.Crmno).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.MaknaCode).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.RequestId).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.EndPointAddress).HasColumnType("VARCHAR2").HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasColumnType("VARCHAR2").HasMaxLength(25);
            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.BaseDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.CreateDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();

            #endregion


        }
    }
}
