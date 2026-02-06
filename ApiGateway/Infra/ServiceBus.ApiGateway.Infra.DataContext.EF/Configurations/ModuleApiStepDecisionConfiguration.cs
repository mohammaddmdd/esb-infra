using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using System;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    class ModuleApiStepDecisionConfiguration : IEntityTypeConfiguration<ModuleApiStepDecision>
    {
        public void Configure(EntityTypeBuilder<ModuleApiStepDecision> builder)
        {
            builder.Property(p => p.Id).HasDefaultValueSql("NEWSEQUENTIALID()");
            builder.Property(p => p.Index).IsRequired().HasDefaultValue("0");
            builder.Property(p => p.Condition).HasMaxLength(100).IsRequired();
            builder.Property(p => p.Kind).HasMaxLength(25).IsRequired();
            builder.Property(p => p.CreatedAt).HasColumnType("datetime").IsRequired().HasDefaultValueSql("GETDATE()");
            builder.Property(p => p.UpdatedAt).HasColumnType("datetime").IsRequired().HasDefaultValueSql("GETDATE()");
            builder.Property(p => p.Parameter).HasMaxLength(250).IsRequired();
            builder.Property(p => p.Value).HasMaxLength(250).IsRequired(false);
            builder.Property(p => p.GotoIndex).IsRequired(false);
            builder.Property(p => p.HttpStatusCode);
            builder.Property(p => p.ContentType).HasMaxLength(100);
            builder.Property(p => p.ParamType).HasMaxLength(250).IsRequired();
            builder.HasOne(p => p.ModuleApiStep).WithMany(p => p.ModuleApiStepDecisions);
            builder.Property(p => p.CreatedBy).IsRequired().HasDefaultValueSql("0");
            builder.Property(p => p.UpdatedBy).IsRequired().HasDefaultValueSql("0");
            builder.Property(p => p.Version).IsRequired().HasDefaultValueSql("1");
            builder.Property(p => p.MergeContent).IsRequired().HasDefaultValueSql("0");

        }
    }
}
