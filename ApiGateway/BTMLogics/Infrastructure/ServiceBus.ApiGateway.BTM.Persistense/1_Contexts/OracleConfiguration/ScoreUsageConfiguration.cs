using BTM.Domain.ScoreUsageTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration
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

            builder.ToTable("SCOREUSAGETRANSACTIONS");
            builder.Property(p => p.TransactionId).HasColumnType("VARCHAR2").HasMaxLength(450);
            builder.Property(p => p.Message).HasColumnType("NCLOB");
            builder.Property(p => p.RequestId).HasColumnType("VARCHAR2").HasMaxLength(500);
            builder.Property(p => p.ErrorCode).HasColumnType("VARCHAR2").HasMaxLength(300);
            builder.Property(p => p.TransactionCode).HasColumnType("VARCHAR2").HasMaxLength(500);
            builder.Property(p => p.FromDate).HasColumnType("VARCHAR2").HasMaxLength(50);
            builder.Property(p => p.ToDate).HasColumnType("VARCHAR2").HasMaxLength(50);
            builder.Property(p => p.DepositNumber).HasColumnType("VARCHAR2").HasMaxLength(50);
            builder.Property(p => p.FileNumber).HasColumnType("VARCHAR2").HasMaxLength(500);
            builder.Property(p => p.EndPointAddress).HasColumnType("VARCHAR2").HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasColumnType("VARCHAR2").HasMaxLength(25);
            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.BaseDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.CreateDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.Score).HasColumnType("NUMBER(18,2)");

            #endregion

        }
    }
}
