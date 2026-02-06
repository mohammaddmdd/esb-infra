using BTM.Domain.FailedReverseJobInfos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration
{
    public class FailedReverseJobInfoConfiguration : IEntityTypeConfiguration<FailedReverseJobInfo>
    {
        public void Configure(EntityTypeBuilder<FailedReverseJobInfo> builder)
        {

            #region FailedReverseJobInfo

            builder
                .HasIndex(a => new { a.TransactionId })
                .HasDatabaseName("IX_FailedReverseJobInfo_TransactionId");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasDatabaseName("IX_FailedReverseJobInfo_InsertDate");

            builder
                .HasIndex(a => new { a.TransactionId })
                .HasDatabaseName("IX_FailedReverseJobInfo_TransactionId");

            builder
                .HasIndex(a => new { a.ModuleId })
                .HasDatabaseName("IX_FailedReverseJobInfo_ModuleId")
                .HasFilter("[ModuleId] != 0");

            builder
                .HasIndex(a => new { a.ModuleApiId })
                .HasDatabaseName("IX_FailedReverseJobInfo_ModuleApiId")
                .HasFilter("[ModuleApiId] != 0");

            builder
                .HasIndex(a => new { a.RetryCount })
                .HasDatabaseName("IX_FailedReverseJobInfo_RetryCount");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasDatabaseName("IX_FailedReverseJobInfo_RequestId");

            builder
                .HasIndex(a => new { a.Status })
                .HasDatabaseName("IX_FailedReverseJobInfo_Status");

            builder.ToTable("FAILEDREVERSEJOBINFOS");
            builder.Property(p => p.TransactionId).HasColumnType("VARCHAR2").HasMaxLength(450);
            builder.Property(p => p.EsbRequestZone).HasColumnType("VARCHAR2").HasMaxLength(25).IsUnicode();
            builder.Property(p => p.RequestUrl).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.RequestId).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.CreateDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();

            #endregion

        }
    }
}
