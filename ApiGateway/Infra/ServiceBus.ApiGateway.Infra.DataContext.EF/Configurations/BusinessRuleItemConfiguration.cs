using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    public class BusinessRuleItemConfiguration : IEntityTypeConfiguration<BusinessRuleItem>
    {
        public void Configure(EntityTypeBuilder<BusinessRuleItem> builder)
        {

            builder.HasIndex(p => p.Id).HasDatabaseName("PK_dbo.BusinessRuleItems");
            builder.Property(p => p.InputPlace).HasColumnType("SMALLINT").IsRequired();
            builder.Property(p => p.InputSelectorString).HasMaxLength(500).IsRequired();
            builder.Property(p => p.ExpectedValue).HasMaxLength(4000);
            builder.Property(p => p.DeletePath).HasMaxLength(500);
            builder.Property(p => p.IsMandetory).IsRequired().HasDefaultValue(false);
            builder.Property(p => p.IsActive).IsRequired().ValueGeneratedNever().HasDefaultValue(true);

        }
    }
}