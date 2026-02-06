using BTM.Domain.DepositUsageTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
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

            builder.Property(p => p.TransactionId).HasMaxLength(450);
            builder.Property(p => p.Message).HasColumnType("nvarchar(max)");
            builder.Property(p => p.RequestId).HasMaxLength(500);
            builder.Property(p => p.EndPointAddress).HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasMaxLength(25);
            builder.Property(p => p.DepositNumber).HasMaxLength(50);
            builder.Property(p => p.FileNumber).HasMaxLength(100);
            builder.Property(p => p.BranchCode).HasMaxLength(10);
            builder.Property(p => p.ReturnTerm).HasMaxLength(10);
            builder.Property(p => p.ScoreStorageType).HasMaxLength(100);
            builder.Property(p => p.TransactionCode).HasMaxLength(200);
            builder.Property(p => p.ErrorCode).HasMaxLength(50);
        }
    }
}