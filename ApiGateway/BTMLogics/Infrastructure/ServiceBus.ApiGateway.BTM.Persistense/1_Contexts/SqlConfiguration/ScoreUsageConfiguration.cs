using BTM.Domain.ScoreUsageTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
{
    public class ScoreUsageConfiguration : IEntityTypeConfiguration<ScoreUsageTransaction>
    {
        public void Configure(EntityTypeBuilder<ScoreUsageTransaction> builder)
        {
            #region ScoreUsage

            builder
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_ScoreUsageTransaction_TransactionId");

            builder
               .HasIndex(a => new { a.IsSuccess })
               .HasName("IX_ScoreUsageTransaction_IsSuccess");

            builder
               .HasIndex(a => new { a.CreateDateTime })
               .HasName("IX_ScoreUsageTransaction_CreateDateTime");

            builder
               .HasIndex(a => new { a.InsertDate })
               .HasName("IX_ScoreUsageTransaction_InsertDate");

            builder
               .HasIndex(a => new { a.RequestId })
               .HasName("IX_ScoreUsageTransaction_RequestId");

            builder
               .HasIndex(a => new { a.BaseDateTime })
               .HasName("IX_ScoreUsageTransaction_BaseDateTime");

            builder
               .HasIndex(a => new { a.TransactionType })
               .HasName("IX_ScoreUsageTransaction_TransactionType");

            builder
               .HasIndex(a => new { a.RsCode })
               .HasName("IX_ScoreUsageTransaction_RsCode");

            builder.Property(p => p.TransactionId).HasMaxLength(450);
            builder.Property(p => p.Message).HasMaxLength(4000);
            builder.Property(p => p.RequestId).HasMaxLength(500);
            builder.Property(p => p.ErrorCode).HasMaxLength(300);
            builder.Property(p => p.TransactionCode).HasMaxLength(500);
            builder.Property(p => p.FromDate).HasMaxLength(50);
            builder.Property(p => p.ToDate).HasMaxLength(50);
            builder.Property(p => p.DepositNumber).HasMaxLength(50);
            builder.Property(p => p.FileNumber).HasMaxLength(500);
            builder.Property(p => p.EndPointAddress).HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasMaxLength(25);

            #endregion

        }
    }
}
