using BTM.Domain.DepositUsageTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration
{
    public class DepositUsageTransactionConfiguration : IEntityTypeConfiguration<DepositUsageTransaction>
    {
        public void Configure(EntityTypeBuilder<DepositUsageTransaction> builder)
        {
            builder
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_DepositUsageTransaction_TransactionId");

            builder
               .HasIndex(a => new { a.IsSuccess })
               .HasName("IX_DepositUsageTransaction_IsSuccess");

            builder
               .HasIndex(a => new { a.CreateDateTime })
               .HasName("IX_DepositUsageTransaction_CreateDateTime");

            builder
               .HasIndex(a => new { a.InsertDate })
               .HasName("IX_DepositUsageTransaction_InsertDate");

            builder
               .HasIndex(a => new { a.RequestId })
               .HasName("IX_DepositUsageTransaction_RequestId");

            builder
               .HasIndex(a => new { a.BaseDateTime })
               .HasName("IX_DepositUsageTransaction_BaseDateTime");

            builder
               .HasIndex(a => new { a.TransactionType })
               .HasName("IX_DepositUsageTransaction_TransactionType");

            builder
               .HasIndex(a => new { a.RsCode })
               .HasName("IX_DepositUsageTransaction_RsCode");

            builder
               .HasIndex(a => new { a.DepositNumber })
               .HasName("IX_DepositUsageTransaction_DepositNumber");

            builder
               .HasIndex(a => new { a.FileNumber })
               .HasName("IX_DepositUsageTransaction_FileNumber");

            builder
               .HasIndex(a => new { a.TransactionCode })
               .HasName("IX_DepositUsageTransaction_TransactionCode");

            builder.ToTable("DEPOSITUSAGETRANSACTIONS");
            builder.Property(p => p.TransactionId).HasColumnType("VARCHAR2").HasMaxLength(450);
            builder.Property(p => p.Message).HasColumnType("NCLOB");
            builder.Property(p => p.RequestId).HasColumnType("VARCHAR2").HasMaxLength(500);
            builder.Property(p => p.EndPointAddress).HasColumnType("VARCHAR2").HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasColumnType("VARCHAR2").HasMaxLength(25);
            builder.Property(p => p.DepositNumber).HasColumnType("VARCHAR2").HasMaxLength(50);
            builder.Property(p => p.FileNumber).HasColumnType("VARCHAR2").HasMaxLength(100);
            builder.Property(p => p.BranchCode).HasColumnType("VARCHAR2").HasMaxLength(10);
            builder.Property(p => p.ReturnTerm).HasColumnType("VARCHAR2").HasMaxLength(10);
            builder.Property(p => p.ScoreStorageType).HasColumnType("VARCHAR2").HasMaxLength(100);
            builder.Property(p => p.TransactionCode).HasColumnType("VARCHAR2").HasMaxLength(200);
            builder.Property(p => p.ErrorCode).HasColumnType("VARCHAR2").HasMaxLength(50);
            builder.Property(p => p.UsedAmount).HasColumnType("NUMBER(18,2)");
            builder.Property(p => p.Rate).HasColumnType("NUMBER(18,2)");
            builder.Property(p => p.RemainingAmount).HasColumnType("NUMBER(18,2)");
            builder.Property(p => p.UsedAverageAmount).HasColumnType("NUMBER(18,2)");
            builder.Property(p => p.Amount).HasColumnType("NUMBER(18,2)");
            builder.Property(p => p.StandardRate).HasColumnType("NUMBER(18,2)");
            builder.Property(p => p.RemainingWithRate).HasColumnType("NUMBER(18,2)");
            builder.Property(p => p.FromDate).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.ToDate).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.BaseDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.CreateDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
        }
    }
}