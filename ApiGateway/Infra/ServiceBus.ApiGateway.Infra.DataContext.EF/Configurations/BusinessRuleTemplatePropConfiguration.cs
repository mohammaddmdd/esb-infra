using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    public class BusinessRuleTemplatePropConfiguration : IEntityTypeConfiguration<BusinessRuleTemplateProp>
    {
        public void Configure(EntityTypeBuilder<BusinessRuleTemplateProp> builder)
        {

            builder.Property(p => p.PropName).HasMaxLength(50).IsRequired();
            builder.Property(p => p.PropTitle).HasMaxLength(50).IsRequired();
            builder.HasMany(s => s.BusinessRuleItems);
        }
    }
}
