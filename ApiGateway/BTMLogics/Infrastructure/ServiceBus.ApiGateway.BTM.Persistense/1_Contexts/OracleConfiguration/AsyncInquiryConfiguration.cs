using BTM.Domain.AsyncInqueryRequest;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration
{
    public class AsyncInquiryConfiguration : IEntityTypeConfiguration<AsyncInquiry>
    {
        public void Configure(EntityTypeBuilder<AsyncInquiry> builder)
        {
            builder
               .HasIndex(a => new { a.TrackerId })
               .HasDatabaseName("IX_AsyncInquiryRequest_TrackerId");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_AsyncInquiryRequest_RequestId");

            builder
                .HasIndex(a => new { a.ClientId })
                .HasName("IX_AsyncInquiryRequest_ClientId");

            builder
                .HasIndex(a => new { a.ModuleApiId })
                .HasName("IX_AsyncInquiryRequest_ModuleApiId");

            builder
                .HasIndex(a => new { a.RegistrationDate })
                .HasName("IX_AsyncInquiryRequest_RegistrationDate");

            builder
                .HasIndex(a => new { a.CompleteDate })
                .HasName("IX_AsyncInquiryRequest_CompleteDate");

            builder.ToTable("ASYNC_INQUIRY");

            builder.Property(p => p.TrackerId).HasColumnType("VARCHAR2").HasMaxLength(450).IsUnicode();
            builder.Property(p => p.RequestId).HasColumnType("VARCHAR2").HasMaxLength(500);
            builder.Property(p => p.QueueRequest).HasColumnType("NCLOB");
            builder.Property(p => p.FileErrorResponse).HasColumnType("NCLOB").HasDefaultValue(null).IsRequired(false);
            builder.Property(p => p.ExecutorZone).HasColumnType("NVARCHAR2(25)");
            builder.Property(p => p.RegistrationDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.CompleteDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired(false);
        }
    }

    public class AsyncInquiryDetailConfiguration : IEntityTypeConfiguration<AsyncInquiryDetail>
    {
        public void Configure(EntityTypeBuilder<AsyncInquiryDetail> builder)
        {
            builder
               .HasIndex(a => new { a.RefId })
               .HasDatabaseName("IX_AsyncInquiryRequestDetail_RefId");

            builder.ToTable("ASYNC_INQUIRY_DETAIL");

            builder.Property(p => p.RequestBody).HasColumnType("NCLOB").IsRequired(false);
            builder.Property(p => p.LastTryTime).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.UpdateDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.ResponseBody).HasColumnType("NCLOB").IsRequired(false);
            builder.Property(p => p.ResponseDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired(false);
            builder.Property(p => p.RsCode).IsRequired(false);
        }
    }

    public class AsyncInquiryFileConfiguration : IEntityTypeConfiguration<AsyncInquiryFile>
    {
        public void Configure(EntityTypeBuilder<AsyncInquiryFile> builder)
        {
            builder.ToTable("ASYNC_INQUIRY_FILE");

            builder.Property(p => p.UpdateDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.Path).HasColumnType("NCLOB");
        }
    }
}
