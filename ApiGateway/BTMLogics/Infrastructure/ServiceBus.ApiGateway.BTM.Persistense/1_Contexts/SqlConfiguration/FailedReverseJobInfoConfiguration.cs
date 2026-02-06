using BTM.Domain.FailedReverseJobInfos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
{
    public class FailedReverseJobInfoConfiguration : IEntityTypeConfiguration<FailedReverseJobInfo>
    {
        public void Configure(EntityTypeBuilder<FailedReverseJobInfo> builder)
        {

            #region FailedReverseJobInfo

            builder
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_FailedReverseJobInfo_TransactionId");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_FailedReverseJobInfo_InsertDate");

            builder
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_FailedReverseJobInfo_TransactionId");

            builder
                .HasIndex(a => new { a.ModuleId })
                .HasName("IX_FailedReverseJobInfo_ModuleId")
                .HasFilter("[ModuleId] != 0");

            builder
                .HasIndex(a => new { a.ModuleApiId })
                .HasName("IX_FailedReverseJobInfo_ModuleApiId")
                .HasFilter("[ModuleApiId] != 0");

            builder
                .HasIndex(a => new { a.RetryCount })
                .HasName("IX_FailedReverseJobInfo_RetryCount");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_FailedReverseJobInfo_RequestId");

            builder
                .HasIndex(a => new { a.Status })
                .HasName("IX_FailedReverseJobInfo_Status");

            builder.Property(p => p.TransactionId).HasMaxLength(450);
            builder.Property(p => p.EsbRequestZone).HasColumnType("nvarchar(25)");
            builder.Property(p => p.RequestUrl).HasMaxLength(500);
            builder.Property(p => p.RequestId).HasMaxLength(500);

            #endregion

        }
    }
}
