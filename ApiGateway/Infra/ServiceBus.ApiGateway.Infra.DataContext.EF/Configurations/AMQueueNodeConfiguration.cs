using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using System;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    public class AMQueueNodeConfiguration : IEntityTypeConfiguration<AMQueueNode>
    {
        public void Configure(EntityTypeBuilder<AMQueueNode> builder)
        {
            builder.HasKey(e => new { e.AMQueueId, e.NodeId }).HasName("PK_dbo.AMQueueNodes");
        }
    }
}
