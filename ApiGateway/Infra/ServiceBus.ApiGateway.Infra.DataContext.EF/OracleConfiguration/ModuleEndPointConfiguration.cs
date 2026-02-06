using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{
    class ModuleEndPointConfiguration : IEntityTypeConfiguration<ModuleEndPoint>
    {
        public void Configure(EntityTypeBuilder<ModuleEndPoint> builder)
        {
            builder.Property(p => p.Url).HasColumnType("VARCHAR2").HasMaxLength(200).IsRequired();
            builder.Property(p => p.ContentType).HasColumnType("VARCHAR2").HasMaxLength(100);
            builder.Property(p => p.CreatedAt).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired().HasDefaultValueSql("LOCALTIMESTAMP");
            builder.Property(p => p.UpdatedAt).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired().HasDefaultValueSql("LOCALTIMESTAMP");
            builder.Property(p => p.SSLPolicy).HasDefaultValue<ModuleEndpointSSLPolicy>(ModuleEndpointSSLPolicy.NoCertificate);
            builder.Property(p => p.Certificate).HasColumnType("BLOB");

        }
    }
}
