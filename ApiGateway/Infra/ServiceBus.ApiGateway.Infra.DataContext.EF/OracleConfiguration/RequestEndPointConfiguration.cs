using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using System;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{

    class RequestEndPointConfiguration : IEntityTypeConfiguration<RequestEndPoint>
    {
        public void Configure(EntityTypeBuilder<RequestEndPoint> builder)
        {
            builder.Property(p => p.Name).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.Address).HasColumnType("VARCHAR2").HasMaxLength(1000).IsUnicode();
            builder.Property(p => p.ThumbPrint).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.Id).HasColumnType("VARCHAR2").HasMaxLength(40).HasConversion(v => v.ToString().ToUpper(), v => Guid.Parse(v.ToUpper()));
            builder.Property(p => p.IncludeCertificate).HasDefaultValue<bool>(false);
            builder.Property(p => p.CreatedAt).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.Certificate).HasColumnType("BLOB");
            builder.Property(p => p.CertificatePassword).HasColumnType("VARCHAR2").HasMaxLength(2000);
            builder.Property(p => p.CommunicationType).HasColumnName("Communication_Type");
            builder.Property(p => p.QueueUsername).HasColumnType("VARCHAR2").HasColumnName("Queue_Username").IsRequired(false).HasMaxLength(200).IsUnicode();
            builder.Property(p => p.QueuePassword).HasColumnType("VARCHAR2").HasColumnName("Queue_Password").IsRequired(false).HasMaxLength(200).IsUnicode();
            builder.Property(p => p.UpdateAt).HasColumnName("Update_At").HasMaxLength(6).HasColumnType("TIMESTAMP").IsRequired(false);
        }
    }
}
