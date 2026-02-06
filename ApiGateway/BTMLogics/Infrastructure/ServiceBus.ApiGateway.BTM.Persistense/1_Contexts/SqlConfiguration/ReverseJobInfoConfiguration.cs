using BTM.Domain.ReverseJobInfos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
{
    public class ReverseJobInfoConfiguration : IEntityTypeConfiguration<ReverseJobInfo>
    {
        public void Configure(EntityTypeBuilder<ReverseJobInfo> builder)
        {
            #region ReverseJobInfo

            builder
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_ReverseJobInfo_TransactionId");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_ReverseJobInfo_InsertDate");

            builder
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_ReverseJobInfo_TransactionId");

            builder
                .HasIndex(a => new { a.ModuleId })
                .HasName("IX_ReverseJobInfo_ModuleId")
                .HasFilter("[ModuleId] != 0");

            builder
                .HasIndex(a => new { a.ModuleApiId })
                .HasName("IX_ReverseJobInfo_ModuleApiId")
                .HasFilter("[ModuleApiId] != 0");

            builder
                .HasIndex(a => new { a.RetryCount })
                .HasName("IX_ReverseJobInfo_RetryCount");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_ReverseJobInfo_RequestId");

            builder.Property(p => p.TransactionId).HasMaxLength(450);
            builder.Property(p => p.EsbRequestZone).HasColumnType("nvarchar(25)");
            builder.Property(p => p.RequestUrl).HasMaxLength(500);
            builder.Property(p => p.RequestId).HasMaxLength(500);

            #endregion

        }
    }
}
