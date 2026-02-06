using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using System;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{
    public class BusinessRuleTemplateConfiguration : IEntityTypeConfiguration<BusinessRuleTemplate>
    {
        public void Configure(EntityTypeBuilder<BusinessRuleTemplate> builder)
        {
            builder.Property(p => p.Id).HasColumnType("VARCHAR2").HasMaxLength(40).HasConversion(v => v.ToString().ToUpper(), v => Guid.Parse(v.ToUpper()));
            builder.Property(p => p.Title).HasColumnType("VARCHAR2").HasMaxLength(50).IsRequired().IsUnicode();
            builder.Property(p => p.RuleType).IsRequired();
            builder.Property(p => p.IsActive).IsRequired();

            builder.HasMany(s => s.BusinessRuleTemplateProps)
                .WithOne(c => c.BusinessRuleTemplate)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasMany(s => s.BusinessRuleTemplateMediators)
                .WithOne(c => c.BusinessRuleTemplate);

            builder.HasMany(s => s.BusinessRuleTemplatePropTypeMaps)
                .WithOne(c => c.BusinessRuleTemplate);

            builder.HasMany(s => s.BusinessRules)
                .WithOne(c => c.BusinessRuleTemplate)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }

}
