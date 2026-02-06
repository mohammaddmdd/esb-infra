using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    public class EventBusTopicModuleApiConfiguration : IEntityTypeConfiguration<EventBusTopicModuleApi>
    {
        public void Configure(EntityTypeBuilder<EventBusTopicModuleApi> builder)
        {
            builder.HasIndex(t => new { t.EventBusTopicId, t.ModuleApiId }).IsUnique(); 
            builder.Property(p => p.GroupId).HasMaxLength(800).IsRequired().IsUnicode();

        }
    }
}
