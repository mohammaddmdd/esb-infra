using BTM.Domain.AsyncInqueryRequest;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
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

            builder.Property(p => p.TrackerId).HasMaxLength(450).IsUnicode();
            builder.Property(p => p.RequestId).HasMaxLength(500);
            builder.Property(p => p.ExecutorZone).HasColumnType("nvarchar(25)");
            builder.Property(p => p.CompleteDate).IsRequired(false);
        }
    }

    public class AsyncInquiryDetailConfiguration : IEntityTypeConfiguration<AsyncInquiryDetail>
    {
        public void Configure(EntityTypeBuilder<AsyncInquiryDetail> builder)
        {
            builder
                .HasIndex(a => new { a.RefId })
                .HasDatabaseName("IX_AsyncInquiryRequestDetail_RefId");

            builder.Property(p => p.RefId).HasMaxLength(500).IsUnicode();
            builder.Property(p => p.ResponseBody).IsRequired(false);
            builder.Property(p => p.ResponseDate).IsRequired(false);
            builder.Property(p => p.RsCode).IsRequired(false);
        }
    }

    public class AsyncInquiryFileConfiguration : IEntityTypeConfiguration<AsyncInquiryFile>
    {
        public void Configure(EntityTypeBuilder<AsyncInquiryFile> builder)
        {
            builder.Property(p => p.UpdateDate).IsRequired();
        }
    }
}
