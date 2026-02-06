using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using System;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{
    public class RequestLogConfiguration : IEntityTypeConfiguration<RequestLog>
    {
        public void Configure(EntityTypeBuilder<RequestLog> builder)
        {
            //builder.HasIndex(m => m.Id)
            //    .HasDatabaseName("IX_RequestLog_Id").IsUnique().IsClustered(false);


            builder.HasIndex(m => new { m.RequestDateTime, m.ModuleApiId })
                .HasDatabaseName("IX_RequestLogs_ApiIdReqDate").IsUnique(false);

            builder.HasIndex(m => m.ResponseDateTime)
                .HasDatabaseName("IX_RequestLog_ResponseDateTime").IsUnique(false);

            builder.HasIndex(m => m.IsSuccessStatusCode)
                .HasDatabaseName("IX_RequestLog_IsSuccessStatusCode").IsUnique(false);

            builder.HasIndex(m => m.ModuleId)
                .HasDatabaseName("IX_RequestLog_ModuleId").IsUnique(false);

            builder.HasIndex(m => m.ModuleApiId)
                .HasDatabaseName("IX_RequestLog_ModuleApiId").IsUnique(false);

            builder.HasIndex(m => m.ClientId)
                .HasDatabaseName("IX_RequestLog_ClientId").IsUnique(false);

            builder.HasIndex(m => m.RequestId)
                .HasDatabaseName("IX_RequestLog_RequestId").IsUnique(false);

            builder.HasIndex(m => m.SubscriptionApiId)
                .HasDatabaseName("IX_RequestLog_SubscriptionApiId").IsUnique(false);

            builder.HasIndex(m => m.HttpStatusCode)
                .HasDatabaseName("IX_RequestLog_HttpStatusCode").IsUnique(false);

            builder.HasIndex(m => m.RequestDateTime)
                .HasDatabaseName("IX_RequestLog_RequestDateTime").IsUnique(false).IsClustered(false);

            builder.HasIndex(m => m.FromCache)
                .HasDatabaseName("IX_RequestLog_FromCache").IsUnique(false);

            builder.Property(p => p.EsbRequestZone).HasColumnType("VARCHAR2").HasMaxLength(25);
            builder.Property(p => p.RequestIp).HasColumnType("VARCHAR2").HasMaxLength(25).IsUnicode();
            builder.Property(p => p.EsbResponseTimes).HasColumnType("VARCHAR2").HasMaxLength(200).IsUnicode();
            builder.Property(p => p.ProxyResponseTimes).HasColumnType("VARCHAR2").HasMaxLength(200).IsUnicode();
            builder.Property(p => p.RequestId).HasColumnType("VARCHAR2").HasMaxLength(250).IsUnicode();
            builder.Property(p => p.RequestDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.ResponseDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.Id).HasColumnType("VARCHAR2").HasMaxLength(40).HasConversion(v => v.ToString().ToUpper(), v => Guid.Parse(v.ToUpper()));
            builder.Property(p => p.FromCache).HasDefaultValue<bool>(false);
            builder.Property(p => p.ResponseDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6).HasDefaultValueSql("LOCALTIMESTAMP");
            builder.Property(p => p.HttpRequestCallType).HasColumnType("VARCHAR2").HasMaxLength(20);
            builder.Property(p => p.ResponseBody).HasColumnType("NCLOB");
            builder.Property(p => p.RequestBody).HasColumnType("NCLOB");
            builder.Property(p => p.RequestUrl).HasColumnType("NCLOB");
            builder.Property(p => p.ResponseRsCode).HasColumnType("VARCHAR2").HasMaxLength(255);
            builder.Property(p => p.ProxyIp).HasColumnType("VARCHAR2").HasMaxLength(25);
            builder.Property(p => p.ProxyEndPointUrl).HasColumnType("VARCHAR2").HasMaxLength(500);
        }
    }

}
