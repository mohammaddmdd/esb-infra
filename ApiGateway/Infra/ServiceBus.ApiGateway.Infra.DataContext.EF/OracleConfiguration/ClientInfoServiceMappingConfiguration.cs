using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{
    class ClientInfoServiceMappingConfiguration : IEntityTypeConfiguration<ClientInfoServiceMapping>
    {
        public void Configure(EntityTypeBuilder<ClientInfoServiceMapping> builder)
        {
            builder.ToTable("CLIENTINFOSERVICEMAPPINGS");
            builder.Property(p => p.EsbApiId).HasColumnType("VARCHAR2").HasMaxLength(50).IsRequired().IsUnicode();
            builder.Property(p => p.ClientInfoServiceId).HasColumnType("VARCHAR2").HasMaxLength(50).IsRequired().IsUnicode();
        }
    }
}
