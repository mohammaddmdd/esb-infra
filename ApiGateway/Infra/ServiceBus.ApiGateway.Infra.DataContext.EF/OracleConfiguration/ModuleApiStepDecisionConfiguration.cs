using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using System;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{
    class ModuleApiStepDecisionConfiguration : IEntityTypeConfiguration<ModuleApiStepDecision>
    {
        public void Configure(EntityTypeBuilder<ModuleApiStepDecision> builder)
        {
            builder.Property(p => p.Index).IsRequired().HasDefaultValue("0");
            builder.Property(p => p.Condition).HasColumnType("VARCHAR2").HasMaxLength(100).IsRequired();
            builder.Property(p => p.Kind).HasColumnType("VARCHAR2").HasMaxLength(25).IsRequired();
            builder.Property(p => p.CreatedAt).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired().HasDefaultValueSql("LOCALTIMESTAMP");
            builder.Property(p => p.UpdatedAt).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired().HasDefaultValueSql("LOCALTIMESTAMP");
            builder.Property(p => p.Parameter).HasColumnType("VARCHAR2").HasMaxLength(250).IsRequired();
            builder.Property(p => p.Value).HasColumnType("VARCHAR2").HasMaxLength(250).IsRequired(false);
            builder.Property(p => p.ParamType).HasColumnType("VARCHAR2").HasMaxLength(250).IsRequired();
            builder.Property(p => p.GotoIndex).IsRequired(false);
            builder.Property(p => p.HttpStatusCode);
            builder.Property(p => p.ContentType).HasColumnType("VARCHAR2").HasMaxLength(100);
            builder.HasOne(p => p.ModuleApiStep).WithMany(p => p.ModuleApiStepDecisions);
            builder.Property(p => p.CreatedBy).IsRequired().HasDefaultValueSql("0");
            builder.Property(p => p.UpdatedBy).IsRequired().HasDefaultValueSql("0");
            builder.Property(p => p.Version).IsRequired().HasDefaultValueSql("1");
            builder.Property(p => p.Id).HasColumnType("VARCHAR2").HasMaxLength(40).HasConversion(v => v.ToString().ToUpper(), v => Guid.Parse(v.ToUpper()));
            builder.Property(p => p.Response).HasColumnType("NCLOB");
            builder.Property(p => p.MergeContent).HasDefaultValue(false);
        }
    }
}
