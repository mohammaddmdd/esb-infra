using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Infra.Log;
using System;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{

    class ModuleApiStepConfiguration : IEntityTypeConfiguration<ModuleApiStep>
    {
        public void Configure(EntityTypeBuilder<ModuleApiStep> builder)
        {
            builder.Property(p => p.Name).HasColumnType("VARCHAR2").HasMaxLength(500).IsRequired().IsUnicode();
            builder.Property(p => p.NameSpace).HasColumnType("VARCHAR2").HasMaxLength(500).IsRequired();
            builder.Property(p => p.AttachPath).HasColumnType("VARCHAR2").IsUnicode().IsUnicode().HasMaxLength(500);
            builder.Property(p => p.RequestQueue).HasColumnType("VARCHAR2").HasMaxLength(800).HasColumnName("Request_Queue").IsUnicode();
			builder.Property(p => p.ResponseQueue).HasColumnType("VARCHAR2").HasMaxLength(800).HasColumnName("Response_Queue").IsUnicode();
			builder.Property(p => p.CreatedAt).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.UpdatedAt).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.HasOne(p => p.Mediator).WithMany(t => t.ModuleApiSteps).HasForeignKey("Mediator_Id");
            builder.HasOne(p => p.ModuleApi).WithMany(t => t.ModuleApiSteps).HasForeignKey("ModuleApi_Id");
            builder.HasOne(p => p.RequestEndPoint).WithMany(t => t.ModuleApiSteps).HasForeignKey("RequestEndPoint_Id");
            builder.Property(p => p.RequestEndPoint_Id).HasDefaultValue(null);
            builder.Property(p => p.RequestTimeout).HasDefaultValue("0").IsRequired();
            builder.Property(p => p.SkipProviderErrors).HasDefaultValue("0").IsRequired();
            builder.Property(p => p.UseSimulator).HasDefaultValue<bool>(false).IsRequired();
            builder.Property(p => p.PersistEndpointReq).HasDefaultValue<bool>(false).IsRequired();
            builder.Property(p => p.IsIgnoreCookie).HasDefaultValue<bool>(false).IsRequired();
            builder.Property(p => p.StepRunningKind).IsRequired().HasDefaultValue(StepRunningKind.Sync);
            builder.Property(p => p.MediatorStepKind).IsRequired().HasDefaultValue(MediatorStepKind.Standard);
            builder.Property(p => p.RecordStepData).IsRequired(false).HasColumnName("Record_Step_Data").HasColumnType("VARCHAR2").HasMaxLength(100).HasDefaultValue(null);
            builder.Property(p => p.Zone).HasColumnType("VARCHAR2").HasMaxLength(100).IsRequired(true).HasDefaultValue("Dmz");
            builder.Property(p => p.IsActive).ValueGeneratedNever().HasDefaultValue<bool>(true).IsRequired();
            builder.Property(p => p.CryptographyAlgorithm).HasDefaultValue(null);
            builder.Property(p => p.Id).HasColumnType("VARCHAR2").HasMaxLength(40).HasConversion(v => v.ToString().ToUpper(), v => Guid.Parse(v.ToUpper()));
            builder.HasOne(a => a.ModuleApiStepDataMapping).WithOne(a => a.ModuleApiStep);
            builder.Property(p => p.UsingVersion).HasColumnType("VARCHAR2").HasMaxLength(10);
            builder.Property(p => p.SendAckBeforeProcess).HasDefaultValue(null);
            builder.Property(p => p.UseHttpRequestQueue).HasDefaultValue<bool>(false).IsRequired();
            builder.Property(p => p.ParentStepId).HasColumnType("VARCHAR2").HasMaxLength(40).HasConversion(v => v.ToString().ToUpper(), v => Guid.Parse(v.ToUpper()));
            builder.Property(p => p.OperationKind).HasDefaultValue(ApiStepOperationKind.Standard);
            builder.Property(p => p.ClientAccessKind).HasDefaultValue(ClientAccessKind.BlackList);
			builder.Property(p => p.IsServiceLevelTransaction).HasColumnName("IS_SERVICE_LEVEL_TRANSACTION").HasDefaultValue<bool>(false).IsRequired();
            builder.Property(p => p.RequestBodyLogState).HasDefaultValue(LogState.Info).HasColumnName("Request_Body_Log_State");
            builder.Property(p => p.ResponseBodyLogState).HasDefaultValue(LogState.Info).HasColumnName("Response_Body_Log_State");
        }
    }
}
