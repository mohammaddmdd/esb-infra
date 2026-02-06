using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Infra.Log;
using System;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    class ModuleApiStepConfiguration : IEntityTypeConfiguration<ModuleApiStep>
    {
        public void Configure(EntityTypeBuilder<ModuleApiStep> builder)
        {
            builder.Property(p => p.Name).HasMaxLength(500).IsRequired();
            builder.Property(p => p.NameSpace).HasColumnType("varchar(500)").IsRequired();
            builder.Property(p => p.AttachPath).IsUnicode().HasMaxLength(500);
            builder.Property(p => p.RequestQueue).HasMaxLength(800).IsUnicode();
			builder.Property(p => p.ResponseQueue).HasMaxLength(800).IsUnicode();
			builder.Property(p => p.CreatedAt).HasColumnType("datetime").IsRequired();
            builder.Property(p => p.UpdatedAt).HasColumnType("datetime").IsRequired();
            builder.HasOne(p => p.Mediator).WithMany(t => t.ModuleApiSteps).HasForeignKey("Mediator_Id");
            builder.HasOne(p => p.ModuleApi).WithMany(t => t.ModuleApiSteps).HasForeignKey("ModuleApi_Id");
            builder.HasOne(p => p.RequestEndPoint).WithMany(t => t.ModuleApiSteps).HasForeignKey("RequestEndPoint_Id");
            builder.Property(p => p.Zone).HasColumnType("varchar(100)").IsRequired(true).HasDefaultValue("Dmz");
            builder.Property(p => p.RequestTimeout).HasDefaultValue("0").IsRequired();
            builder.Property(p => p.SkipProviderErrors).HasDefaultValue("0").IsRequired();
            builder.Property(p => p.UseSimulator).HasDefaultValue<bool>(false).IsRequired();
            builder.Property(p => p.PersistEndpointReq).HasDefaultValue<bool>(false).IsRequired();
            builder.Property(p => p.IsIgnoreCookie).HasDefaultValue<bool>(false).IsRequired();
            builder.Property(p => p.CryptographyAlgorithm).HasDefaultValue(null);
            builder.Property(p => p.StepRunningKind).IsRequired().HasDefaultValue(StepRunningKind.Sync);
            builder.Property(p => p.MediatorStepKind).IsRequired().HasDefaultValue(MediatorStepKind.Standard);
            builder.Property(p => p.RecordStepData).HasMaxLength(100).IsRequired(false).HasDefaultValue(null);
            builder.Property(p => p.IsActive).ValueGeneratedNever().HasDefaultValue<bool>(true).IsRequired();
            builder.HasOne(a => a.ModuleApiStepDataMapping).WithOne(a => a.ModuleApiStep);
            builder.Property(p => p.UsingVersion).HasColumnType("varchar(10)");
            builder.Property(p => p.SendAckBeforeProcess).HasDefaultValue(null);
            builder.Property(p => p.UseHttpRequestQueue).HasDefaultValue(false).IsRequired();
            builder.Property(p => p.OperationKind).HasDefaultValue(ApiStepOperationKind.Standard);
            builder.Property(p => p.ParentStepId).IsRequired(false).HasDefaultValue(null);
            builder.Property(p => p.ClientAccessKind).IsRequired().HasDefaultValue(ClientAccessKind.BlackList);
            builder.Property(p => p.IsServiceLevelTransaction).HasDefaultValue<bool>(false).IsRequired();
            builder.Property(p => p.RequestBodyLogState).HasDefaultValue(LogState.Info);
            builder.Property(p => p.ResponseBodyLogState).HasDefaultValue(LogState.Info);
        }
    }
}
