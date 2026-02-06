using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    public class EventBusTopicConfiguration : IEntityTypeConfiguration<EventBusTopic>
    {
        public void Configure(EntityTypeBuilder<EventBusTopic> builder)
        {
            builder.Property(p => p.Name).HasMaxLength(250).IsRequired().IsUnicode();
            builder.Property(p => p.Address).HasMaxLength(800).IsRequired().IsUnicode();
            builder.Property(p => p.UserName).HasMaxLength(500).IsRequired().IsUnicode();     
            builder.Property(p => p.Password).HasMaxLength(3000).IsRequired().IsUnicode();     
            

        }
    }
}
