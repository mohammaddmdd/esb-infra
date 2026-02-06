using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    public class BusinessRuleTemplatePropOperatorConfiguration : IEntityTypeConfiguration<BusinessRuleTemplatePropOperator>
    {

        public void Configure(EntityTypeBuilder<BusinessRuleTemplatePropOperator> builder)
        {
            builder.Property(p => p.Title).HasMaxLength(50).IsRequired();
            builder.Property(p => p.Name).HasMaxLength(3999);
            builder.Property(p => p.InputType).HasColumnType("SMALLINT");
            builder.HasMany(s => s.BusinessRuleItems);
            builder.HasMany(p => p.BusinessRuleItems)
                .WithOne(p => p.BusinessRuleTemplatePropOperator)
                .OnDelete(DeleteBehavior.NoAction); 

        }
    }
}
