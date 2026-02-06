using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    public class StaticValueConfiguration : IEntityTypeConfiguration<StaticValue>
    {
        public void Configure(EntityTypeBuilder<StaticValue> builder)
        {
            builder.HasKey(p => p.Id).HasName("PK_dbo.StaticValues"); 
            builder.Property(p => p.Name).HasMaxLength(100).IsRequired().IsUnicode();
            builder.Property(p => p.Value).IsUnicode(); 
            builder.Property(p => p.Description).HasMaxLength(500).IsUnicode();
            builder.Property(p => p.ClientId);
            builder.Property(p => p.ModuleId);
            builder.Property(p => p.ModuleApiId);
            builder.Property(p => p.SubscriptionId);
        }
    }
}
