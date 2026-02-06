using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Infra.Log;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{
    public class ModuleApiConfiguration : IEntityTypeConfiguration<ModuleApi>
    {
        public void Configure(EntityTypeBuilder<ModuleApi> builder)
        {
            builder.HasIndex(m => new { m.ModuleId, m.OperationId, m.SoapAction })
                .HasDatabaseName("IX_ModuleId_OperationId_SoapAction").IsUnique();

            builder.HasIndex(m => new { m.ModuleId, m.ApiUrl, m.MethodType, m.SoapAction })
                .HasDatabaseName("IX_ModuleId_ApiUrl_MethodType_SoapAction").IsUnique();

            builder.HasMany(s => s.BusinessRuleMaps)
                .WithOne(c => c.ModuleApi)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(s => s.StaticValues)
                .WithOne(c => c.ModuleApi)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Property(p => p.ApiName).HasColumnType("VARCHAR2").IsUnicode().HasMaxLength(200).IsRequired();
            builder.Property(p => p.CacheExpireTime).HasColumnType("VARCHAR2").IsUnicode().HasMaxLength(500);
            builder.Property(p => p.CacheId).HasColumnType("VARCHAR2").HasMaxLength(50);
            builder.Property(p => p.ApiUrl).HasColumnType("VARCHAR2").HasMaxLength(700).IsRequired();
            builder.Property(p => p.SoapAction).HasColumnType("VARCHAR2").HasMaxLength(500);
            builder.Property(p => p.OperationId).HasColumnType("VARCHAR2").HasMaxLength(150).IsRequired();
            builder.Property(p => p.NoLogItems).HasColumnType("VARCHAR2").HasMaxLength(150);
            builder.Property(p => p.SoapOutputTag).HasColumnType("VARCHAR2").HasMaxLength(100);
            builder.Property(p => p.MediatorNamespace).HasColumnType("VARCHAR2").IsUnicode().HasMaxLength(500);
            builder.Property(p => p.IrreversibleMediator).HasColumnType("VARCHAR").HasMaxLength(100);
            builder.Property(p => p.CacheValidResponse).HasColumnType("VARCHAR2").IsUnicode().HasMaxLength(500);
            builder.Property(p => p.CreatedAt).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.UpdatedAt).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.IsActive).HasDefaultValue<bool>(false);
            builder.Property(p => p.MaxCountInGroupServices).HasDefaultValue("0");
            builder.Property(p => p.CreatedBy).HasDefaultValue("0");
            builder.Property(p => p.UpdatedBy).HasDefaultValue("0");
            builder.Property(p => p.Version).HasDefaultValue("0");
            builder.Property(p => p.RequestTimeout).HasDefaultValue("0");
            builder.Property(p => p.ExecuteMode).HasDefaultValue("0");
            builder.Property(p => p.SkipFailedReverse).HasDefaultValue<bool>(false);
            builder.Property(p => p.RunningStrategy).HasDefaultValue("0");
            builder.Property(p => p.LastIterationMediatorIndex).HasDefaultValue("0");
            builder.Property(p => p.EnableCaching).HasDefaultValue<bool>(false);
            builder.Property(p => p.SameSessionPattern).HasColumnType("VARCHAR2").HasMaxLength(50);
            builder.Property(p => p.Description).HasColumnType("VARCHAR2").HasMaxLength(2000);
            builder.Property(p => p.IsIgnoreCookie).HasDefaultValue<bool>(false).IsRequired();
            builder.Property(p => p.IsCircuitBreakerActive).HasDefaultValue<bool>(false);
            builder.Property(p => p.CircuitBreakerFailingHttpStatusCodes).HasColumnType("VARCHAR2").HasMaxLength(500);
            builder.Property(p => p.CircuitBreakerFailureTreshholdOnClosedState).HasDefaultValue(0);
            builder.Property(p => p.CircuitBreakerTimeToWaitToChangeStateAsHalfOpenInSeconds).HasDefaultValue(0);
            builder.Property(p => p.Zone).HasColumnType("VARCHAR2").HasMaxLength(100).IsRequired(true).HasDefaultValue("Dmz");
            builder.Property(p => p.InsertRequestBody).HasDefaultValue<bool>(true);
            builder.Property(p => p.DisableRequestLog).HasDefaultValue<bool>(false);
            builder.Property(p => p.InsertResponseBody).HasDefaultValue<bool>(true);
            builder.Property(p => p.RsCodePath).HasColumnType("VARCHAR2").HasMaxLength(500);
            builder.Property(p => p.EnableTransactionGroup).HasDefaultValue<bool>(false);
            builder.Property(p => p.CountTransactionGroup).HasDefaultValue("0");
            builder.Property(p => p.ReverseGroupConfig).HasDefaultValue("0");
            builder.Property(p => p.EnableTransactionReverseGroup).HasDefaultValue<bool>(false);
            builder.Property(p => p.SendAckBeforeProcess).HasDefaultValue(null);
            builder.Property(p => p.CloneFromApiId).HasDefaultValue(null).IsRequired(false);
            builder.Property(p => p.AcceptableMonitoringStatusCodes).HasColumnType("NCLOB");
            builder.Property(p => p.ForceExecPostOperations).HasDefaultValue<bool>(false);
			builder.Property(a => a.BufferBigSizeReq).IsRequired(false);
            builder.Property(a => a.AuthenticationSchema).HasColumnType("VARCHAR2").HasMaxLength(500).IsRequired(false);
            builder.Property(a => a.TransactionQueue).HasMaxLength(500).IsRequired(false);
            builder.Property(p => p.ShowSystemResponseHeaders).IsRequired().HasDefaultValue<bool>(true).HasColumnName("Show_System_Response_Headers");
            builder.Property(p => p.LogState).HasDefaultValue(LogState.Debug).HasColumnName("Log_State");
            builder.Property(p => p.RequestBodyLogState).HasDefaultValue(LogState.Info).HasColumnName("Request_Body_Log_State");
            builder.Property(p => p.ResponseBodyLogState).HasDefaultValue(LogState.Info).HasColumnName("Response_Body_Log_State");

            builder.HasMany(s => s.ModuleCacheApiItems)
              .WithOne(c => c.ModuleApi);

            builder.HasMany(s => s.ModuleApiInputOutputTypes)
             .WithOne(c => c.ModuleApi).OnDelete(DeleteBehavior.NoAction);
            builder.HasMany(s => s.ModuleApiRegexes)
             .WithOne(c => c.ModuleApi).OnDelete(DeleteBehavior.NoAction);
            builder.HasMany(s => s.SubscriptionApis)
             .WithOne(c => c.ModuleApi).OnDelete(DeleteBehavior.NoAction);

            builder.HasMany(s => s.ModuleApiAppSettings)
                .WithOne(c => c.ModuleApi).OnDelete(DeleteBehavior.NoAction);
        }
    }
}
