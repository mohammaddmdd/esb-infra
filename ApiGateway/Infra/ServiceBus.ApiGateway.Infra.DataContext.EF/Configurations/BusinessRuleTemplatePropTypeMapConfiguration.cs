using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    public class BusinessRuleTemplatePropTypeMapConfiguration : IEntityTypeConfiguration<BusinessRuleTemplatePropTypeMap>
    {
        public void Configure(EntityTypeBuilder<BusinessRuleTemplatePropTypeMap> builder)
        {
            builder.HasKey(p => p.Id).HasName("PK_BusinessRuleTemplatePropTypeMaps");
            builder.HasIndex(m => m.Id)
               .HasDatabaseName("PK_dbo.BusinessRuleTemplatePropTypeMaps");
        }
    }
}
