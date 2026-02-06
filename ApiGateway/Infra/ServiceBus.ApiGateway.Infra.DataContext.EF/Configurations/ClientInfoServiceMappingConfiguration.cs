using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    class ClientInfoServiceMappingConfiguration : IEntityTypeConfiguration<ClientInfoServiceMapping>
    {
        public void Configure(EntityTypeBuilder<ClientInfoServiceMapping> builder)
        {
            builder.ToTable("ClientInfoServiceMappings"); 
            builder.Property(p => p.EsbApiId).HasMaxLength(50).IsRequired().IsUnicode();
            builder.Property(p => p.ClientInfoServiceId).HasMaxLength(50).IsRequired().IsUnicode();
        }
    }
}
