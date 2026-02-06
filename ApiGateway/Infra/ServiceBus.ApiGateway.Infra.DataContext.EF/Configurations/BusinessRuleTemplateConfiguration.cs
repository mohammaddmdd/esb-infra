using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    public class BusinessRuleTemplateConfiguration : IEntityTypeConfiguration<BusinessRuleTemplate>
    {
        public void Configure(EntityTypeBuilder<BusinessRuleTemplate> builder)
        {
            builder.Property(p => p.Title).HasMaxLength(50).IsRequired();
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
