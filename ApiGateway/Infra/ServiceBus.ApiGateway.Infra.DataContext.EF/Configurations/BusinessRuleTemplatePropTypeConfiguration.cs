using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    public class BusinessRuleTemplatePropTypeConfiguration : IEntityTypeConfiguration<BusinessRuleTemplatePropType>
    {

        public void Configure(EntityTypeBuilder<BusinessRuleTemplatePropType> builder)
        {
            builder.Property(p => p.Name).HasMaxLength(50).IsRequired();
            builder.Property(p => p.Title).HasMaxLength(50).IsRequired();

            builder.HasMany(s => s.BusinessRuleTemplatePropOperators)
                .WithOne(c => c.BusinessRuleTemplatePropType);

            builder.HasMany(s => s.BusinessRuleTemplateProps)
                .WithOne(c => c.BusinessRuleTemplatePropType)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
