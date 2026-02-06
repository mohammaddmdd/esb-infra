using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    public class BusinessRuleOutputTypeConfiguration : IEntityTypeConfiguration<BusinessRuleOutputType>
    {
        public void Configure(EntityTypeBuilder<BusinessRuleOutputType> builder)
        {
            builder.HasIndex(p => p.Id).HasDatabaseName("PK_dbo.BusinessRuleOutputTypes"); 
            builder.HasIndex(m => m.IsBlackList)
                .HasDatabaseName("IX_BusinessRuleOutputType_IsBlackList").IsUnique(false);

        }
    }
}
