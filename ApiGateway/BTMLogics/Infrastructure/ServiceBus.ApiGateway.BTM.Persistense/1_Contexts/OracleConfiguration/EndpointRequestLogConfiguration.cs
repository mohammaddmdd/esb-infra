using BTM.Domain.EndpointRequestLogs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration
{
    public class EndpointRequestLogConfiguration : IEntityTypeConfiguration<EndpointRequestLog>
    {
        public void Configure(EntityTypeBuilder<EndpointRequestLog> builder)
        {

            #region EndpointRequestLog

            //builder.HasIndex(m => m.Id)
            //    .HasDatabaseName("IX_RequestLog_Id").IsUnique().IsClustered(false);

            builder.HasIndex(m => m.ResponseDateTime)
                .HasDatabaseName("IX_EndPointRequestLog_ResponseDateTime").IsUnique(false);

            builder.HasIndex(m => m.ModuleApiId)
                .HasDatabaseName("IX_EndPointRequestLog_ModuleApiId").IsUnique(false);

            builder.HasIndex(m => m.RequestId)
                .HasDatabaseName("IX_EndPointRequestLog_RequestId").IsUnique(false);

            builder.HasIndex(m => m.HttpStatusCode)
                .HasDatabaseName("IX_EndPointRequestLog_HttpStatusCode").IsUnique(false);

            builder.HasIndex(m => m.ClientId)
                .HasDatabaseName("IX_EndPointRequestLog_ClientId").IsUnique(false);

            builder.ToTable("ENDPOINTREQUESTLOGS");
            builder.HasKey(p => p.Id).HasName("PK_dbo.EndPointRequestLogs");
            builder.Property(p => p.EsbRequestZone).HasColumnType("VARCHAR2").HasMaxLength(25).IsUnicode();
            builder.Property(p => p.ExecutorZone).HasColumnType("VARCHAR2").HasMaxLength(25).IsUnicode();
            builder.Property(p => p.RequestId).HasColumnType("VARCHAR2").HasMaxLength(250).IsUnicode();
            builder.Property(p => p.Id).HasColumnType("VARCHAR2").HasMaxLength(40).HasConversion(v => v.ToString().ToUpper(), v => Guid.Parse(v.ToUpper()));
            builder.Property(p => p.StepId).HasColumnType("VARCHAR2").HasMaxLength(40).HasConversion(v => v.ToString().ToUpper(), v => Guid.Parse(v.ToUpper()));
            builder.Property(p => p.EndPointId).HasColumnType("VARCHAR2").HasMaxLength(40).HasConversion(v => v.ToString().ToUpper(), v => Guid.Parse(v.ToUpper()));
            builder.Property(p => p.RequestBody).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.ResponseBody).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.InsertedDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.ResponseDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.EndPointUrl).HasColumnType("VARCHAR2").HasMaxLength(250).IsUnicode();
            builder.Property(p => p.OperationId).HasColumnType("VARCHAR2").HasMaxLength(250).IsUnicode();
            builder.Property(p => p.ModuleSection).HasColumnType("VARCHAR2").HasMaxLength(250).IsUnicode();

            #endregion

        }
    }
}
