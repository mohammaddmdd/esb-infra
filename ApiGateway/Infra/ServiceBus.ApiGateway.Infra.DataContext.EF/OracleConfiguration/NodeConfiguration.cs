using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{
    public class NodeConfiguration : IEntityTypeConfiguration<Node>
    {
        public void Configure(EntityTypeBuilder<Node> builder)
        {
            builder.Property(p => p.Ip).HasColumnType("VARCHAR2").HasMaxLength(100).IsUnicode().IsRequired();
            builder.Property(p => p.MachineName).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode().IsRequired();

            builder.HasMany(s => s.AMQueueNodes)
             .WithOne(c => c.Node).OnDelete(DeleteBehavior.NoAction);
        }
    }
}
