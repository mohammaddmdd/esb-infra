using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    public class BusinessRuleConfiguration : IEntityTypeConfiguration<BusinessRule>
    { 
        public void Configure(EntityTypeBuilder<BusinessRule> builder)
        {
            
            builder.Property(p => p.Title).HasMaxLength(200).IsRequired();
            builder.Property(p => p.SpecialError).HasMaxLength(4000);
            builder.HasIndex(m => m.IsActive)
                .HasDatabaseName("IX_BusinessRule_IsActive").IsUnique(false);
            builder.HasMany(s => s.BusinessRuleItems)
                .WithOne(c => c.BusinessRule).OnDelete(DeleteBehavior.NoAction);
            builder.HasMany(s => s.BusinessRuleMaps)
                .WithOne(c => c.BusinessRule);
            builder.HasMany(s => s.BusinessRuleOutputTypes)
                .WithOne(c => c.BusinessRule).OnDelete(DeleteBehavior.NoAction);
        }
    }
}
