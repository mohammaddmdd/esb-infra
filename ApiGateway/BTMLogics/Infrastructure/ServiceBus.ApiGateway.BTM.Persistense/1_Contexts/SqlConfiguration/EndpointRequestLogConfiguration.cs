using BTM.Domain.EndpointRequestLogs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
{
    public class EndpointRequestLogConfiguration : IEntityTypeConfiguration<EndpointRequestLog>
    {
        public void Configure(EntityTypeBuilder<EndpointRequestLog> builder)
        {

            #region EndpointRequestLog

            builder.HasIndex(m => m.Id)
                .HasDatabaseName("IX_EndPointRequestLog_Id").IsUnique().IsClustered(false);

            builder.HasIndex(m => m.ResponseDateTime)
                .HasDatabaseName("IX_EndPointRequestLog_ResponseDateTime").IsUnique(false);

            builder.HasIndex(m => m.ModuleApiId)
                .HasDatabaseName("IX_EndPointRequestLog_ModuleApiId").IsUnique(false);

            builder.HasIndex(m => m.RequestId)
                .HasDatabaseName("IX_EndPointRequestLog_RequestId").IsUnique(false);

            builder.HasIndex(m => m.HttpStatusCode)
                .HasDatabaseName("IX_EndPointRequestLog_HttpStatusCode").IsUnique(false);

            builder.HasIndex(m => m.ClientId)
                .HasDatabaseName("IX_RequestLog_ClientId").IsUnique(false);

            builder.HasKey(p => p.Id).HasName("PK_dbo.EndPointRequestLogs");
            builder.Property(p => p.EsbRequestZone).HasColumnType("nvarchar(25)");
            builder.Property(p => p.ExecutorZone).HasColumnType("nvarchar(25)");
            builder.Property(p => p.RequestId).HasMaxLength(250);
            builder.Property(p => p.ResponseDateTime).HasColumnType("datetime");
            builder.Property(p => p.Id).HasDefaultValueSql("NEWSEQUENTIALID()");
            builder.Property(p => p.ResponseDateTime).HasDefaultValueSql("getdate()");
            builder.Property(p => p.ModuleSection).HasMaxLength(250);
            builder.Property(p => p.OperationId).HasMaxLength(250);
            builder.Property(p => p.StepId).HasMaxLength(250);
            builder.Property(p => p.StepIndex).HasMaxLength(25);
            builder.Property(p => p.EndPointId).HasMaxLength(250);
            builder.Property(p => p.EndPointUrl).HasMaxLength(250);
            builder.Property(p => p.InsertedDateTime).HasDefaultValueSql("getdate()");

            #endregion      

        }
    }
}
