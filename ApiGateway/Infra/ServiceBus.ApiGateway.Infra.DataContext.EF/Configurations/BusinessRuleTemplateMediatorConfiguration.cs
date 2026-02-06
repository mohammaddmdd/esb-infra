using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    public class BusinessRuleTemplateMediatorConfiguration : IEntityTypeConfiguration<BusinessRuleTemplateMediator>
    {
        public void Configure(EntityTypeBuilder<BusinessRuleTemplateMediator> builder)
        {
            builder.Property(p => p.Step).IsRequired();

        }
    }
}
