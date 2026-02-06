using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    public class BusinessRuleMapConfiguration : IEntityTypeConfiguration<BusinessRuleMap>
    {
        public void Configure(EntityTypeBuilder<BusinessRuleMap> builder)
        {

            builder.Property(p => p.Title).HasMaxLength(50);
            builder.Property(p => p.SpecialError).HasMaxLength(4000);
            builder.Property(m => m.IsActive); 
           builder.HasIndex(i=>i.IsActive)
               .HasDatabaseName("IX_BusinessRuleModuleApiSubApiMap_IsActive").IsUnique(false);
           builder.HasIndex(m => m.IsOriginal)
                .HasDatabaseName("IX_BusinessRuleModuleApiSubApiMap_IsOriginal").IsUnique(false);
 
        }
    }
}
