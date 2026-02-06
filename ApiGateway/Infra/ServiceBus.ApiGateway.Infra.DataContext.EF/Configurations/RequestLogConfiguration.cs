using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    public class RequestLogConfiguration : IEntityTypeConfiguration<RequestLog>
    {
        public void Configure(EntityTypeBuilder<RequestLog> builder)
        {
            builder.HasIndex(m => m.Id)
                .HasDatabaseName("IX_RequestLog_Id").IsUnique().IsClustered(false);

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

            builder.HasIndex(m => new { m.RequestDateTime, m.ModuleApiId })
                .HasDatabaseName("IX_RequestLogs_ApiIdReqDate").IsUnique(false);


            builder.Property(p => p.EsbRequestZone).HasColumnType("nvarchar(25)");
            builder.Property(p => p.RequestIp).HasMaxLength(25);
            builder.Property(p => p.EsbResponseTimes).HasMaxLength(200);
            builder.Property(p => p.ProxyResponseTimes).HasMaxLength(200);
            builder.Property(p => p.RequestId).HasMaxLength(250);
            builder.Property(p => p.RequestDateTime).HasColumnType("datetime");
            builder.Property(p => p.ResponseDateTime).HasColumnType("datetime").IsRequired();
            builder.Property(p => p.Id).HasDefaultValueSql("NEWSEQUENTIALID()");
            builder.Property(p => p.FromCache).HasDefaultValue<bool>(false);
            builder.Property(p => p.ResponseDateTime).HasDefaultValueSql("getdate()");
            builder.Property(p => p.HttpRequestCallType).HasMaxLength(20);
            builder.Property(p => p.ResponseRsCode).HasMaxLength(255);
            builder.Property(p => p.ProxyIp).HasMaxLength(25);
            builder.Property(p => p.ProxyEndPointUrl).HasMaxLength(500);
        }
    }
}
