using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Infra.Log;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    public class ModuleApiConfiguration : IEntityTypeConfiguration<ModuleApi>
    {
        public void Configure(EntityTypeBuilder<ModuleApi> builder)
        {
            builder.HasIndex(m => new { m.ModuleId, m.OperationId, m.SoapAction })
                .HasDatabaseName("IX_ModuleId&OperationId&SoapAction").IsUnique();

            builder.HasIndex(m => new { m.ModuleId, m.ApiUrl, m.MethodType, m.SoapAction })
                .HasDatabaseName("IX_ModuleId&ApiUrl&MethodType&SoapAction").IsUnique();

            builder.HasMany(s => s.BusinessRuleMaps)
                .WithOne(c => c.ModuleApi)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(s => s.StaticValues)
                .WithOne(c => c.ModuleApi)
                .OnDelete(DeleteBehavior.NoAction);


            builder.Property(p => p.ApiName).IsUnicode().HasMaxLength(200).IsRequired();
            builder.Property(p => p.ApiUrl).HasMaxLength(700).IsRequired();
            builder.Property(p => p.SoapAction).HasMaxLength(500);
            builder.Property(p => p.OperationId).HasMaxLength(150).IsRequired();
            builder.Property(p => p.NoLogItems).HasMaxLength(150);
            builder.Property(p => p.SoapOutputTag).HasColumnType("varchar(100)");
            builder.Property(p => p.MediatorNamespace).IsUnicode().HasMaxLength(500);
            builder.Property(p => p.IrreversibleMediator).HasColumnType("varchar(100)");
            builder.Property(p => p.CacheValidResponse).IsUnicode().HasMaxLength(500);
            builder.Property(p => p.CreatedAt).HasColumnType("datetime").IsRequired();
            builder.Property(p => p.UpdatedAt).HasColumnType("datetime").IsRequired();
            builder.Property(p => p.IsActive).HasDefaultValue<bool>(false);
            builder.Property(p => p.MaxCountInGroupServices).HasDefaultValue("0");
            builder.Property(p => p.Zone).HasColumnType("varchar(100)").IsRequired(true).HasDefaultValue("Dmz");
            builder.Property(p => p.CreatedBy).HasDefaultValue("0");
            builder.Property(p => p.UpdatedBy).HasDefaultValue("0");
            builder.Property(p => p.Version).HasDefaultValue("0");
            builder.Property(p => p.RequestTimeout).HasDefaultValue("0");
            builder.Property(p => p.ExecuteMode).HasDefaultValue("0");
            builder.Property(p => p.SkipFailedReverse).HasDefaultValue<bool>(false);
            builder.Property(p => p.RunningStrategy).HasDefaultValue("0");
            builder.Property(p => p.LastIterationMediatorIndex).HasDefaultValue("0");
            builder.Property(p => p.EnableCaching).HasDefaultValue<bool>(false);
            builder.Property(p => p.CacheId).HasColumnType("varchar(50)");
            builder.Property(p => p.CacheExpireTime).HasMaxLength(500);
            builder.Property(p => p.EnableTransactionGroup).HasDefaultValue<bool>(false);
            builder.Property(p => p.CountTransactionGroup).HasDefaultValue("0");
            builder.Property(p => p.ReverseGroupConfig).HasDefaultValue("0");
            builder.Property(p => p.EnableTransactionReverseGroup).HasDefaultValue<bool>(false);
            builder.Property(p => p.SameSessionPattern).HasMaxLength(50);
            builder.Property(p => p.Description).HasMaxLength(4000);
            builder.Property(p => p.InsertRequestBody).HasDefaultValue<bool>(true);
            builder.Property(p => p.InsertResponseBody).HasDefaultValue<bool>(true);
            builder.Property(p => p.DisableRequestLog).HasDefaultValue<bool>(false);
            builder.Property(p => p.IsIgnoreCookie).HasDefaultValue<bool>(false).IsRequired();
            builder.Property(p => p.IsCircuitBreakerActive).HasDefaultValue<bool>(false);
            builder.Property(p => p.CircuitBreakerFailingHttpStatusCodes).HasMaxLength(500);
            builder.Property(p => p.CircuitBreakerFailureTreshholdOnClosedState).HasDefaultValue(0);
            builder.Property(p => p.CircuitBreakerTimeToWaitToChangeStateAsHalfOpenInSeconds).HasDefaultValue(0);
            builder.Property(p => p.RsCodePath).HasMaxLength(500);
            builder.Property(p => p.ValidateRequestByInputType).HasDefaultValue<bool>(false).IsRequired();
            builder.Property(p => p.SendAckBeforeProcess).HasDefaultValue(null);
            builder.Property(p => p.CloneFromApiId).HasDefaultValue(null).IsRequired(false);
            builder.Property(p => p.ForceExecPostOperations).HasDefaultValue<bool>(false);
			builder.Property(a => a.BufferBigSizeReq).IsRequired(false);
            builder.Property(a => a.AuthenticationSchema).HasColumnType("varchar(500)").IsRequired(false);
            builder.Property(a => a.TransactionQueue).HasMaxLength(500).IsRequired(false);
            builder.Property(p => p.ShowSystemResponseHeaders).IsRequired().HasDefaultValue(true);
            builder.Property(p => p.LogState).HasDefaultValue(LogState.Info);
            builder.Property(p => p.RequestBodyLogState).HasDefaultValue(LogState.Info);
            builder.Property(p => p.ResponseBodyLogState).HasDefaultValue(LogState.Info);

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
