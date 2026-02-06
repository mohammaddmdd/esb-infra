using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    class ClientInfoAccessConfiguration : IEntityTypeConfiguration<ClientInfoAccess>
    {
        public void Configure(EntityTypeBuilder<ClientInfoAccess> builder)
        {
            builder.ToTable("ClientInfoAccesses");
            builder.Property(p => p.UserName).HasMaxLength(100).IsRequired();
            builder.Property(p => p.Ip).HasMaxLength(50).IsRequired();
            builder.Property(p => p.GateType).HasMaxLength(15).IsRequired();
            builder.Property(p => p.Access).HasMaxLength(4000).IsRequired();
        }
    }
}
