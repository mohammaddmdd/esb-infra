using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    public class StaticHeaderConfiguration : IEntityTypeConfiguration<StaticHeader>
    {
        public void Configure(EntityTypeBuilder<StaticHeader> builder)
        {
            builder.ToTable(nameof(StaticHeader));
            builder.Property(p => p.Value).HasMaxLength(3999);
        }
    }
}