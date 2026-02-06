using BTM.Domain.ReverseJobInfos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration
{
    public class ReverseJobInfoConfiguration : IEntityTypeConfiguration<ReverseJobInfo>
    {
        public void Configure(EntityTypeBuilder<ReverseJobInfo> builder)
        {
            #region ReverseJobInfo

            builder
                .HasIndex(a => new { a.TransactionId })
                .HasDatabaseName("IX_ReverseJobInfo_TransactionId");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasDatabaseName("IX_ReverseJobInfo_InsertDate");

            builder
                .HasIndex(a => new { a.TransactionId })
                .HasDatabaseName("IX_ReverseJobInfo_TransactionId");

            builder
                .HasIndex(a => new { a.ModuleId })
                .HasDatabaseName("IX_ReverseJobInfo_ModuleId")
                .HasFilter("[ModuleId] != 0");

            builder
                .HasIndex(a => new { a.ModuleApiId })
                .HasDatabaseName("IX_ReverseJobInfo_ModuleApiId")
                .HasFilter("[ModuleApiId] != 0");

            builder
                .HasIndex(a => new { a.RetryCount })
                .HasDatabaseName("IX_ReverseJobInfo_RetryCount");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasDatabaseName("IX_ReverseJobInfo_RequestId");

            builder.ToTable("REVERSEJOBINFOS");
            builder.Property(p => p.TransactionId).HasColumnType("VARCHAR2").HasMaxLength(450);
            builder.Property(p => p.EsbRequestZone).HasColumnType("VARCHAR2").HasMaxLength(25).IsUnicode();
            builder.Property(p => p.RequestUrl).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.RequestId).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.ExpirationMessageDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.CreateDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.AccessToken).HasColumnType("VARCHAR2").HasMaxLength(2000);
            


            #endregion

        }
    }
}
