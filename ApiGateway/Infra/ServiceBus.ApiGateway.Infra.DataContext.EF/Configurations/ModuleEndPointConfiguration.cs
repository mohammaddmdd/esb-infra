using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    class ModuleEndPointConfiguration : IEntityTypeConfiguration<ModuleEndPoint>
    {
        public void Configure(EntityTypeBuilder<ModuleEndPoint> builder)
        {
            builder.Property(p => p.Url).HasColumnType("varchar(200)").IsRequired();
            builder.Property(p => p.ContentType).HasColumnType("varchar(100)");
            builder.Property(p => p.CreatedAt).HasColumnType("datetime").HasDefaultValueSql("getdate()").IsRequired();
            builder.Property(p => p.UpdatedAt).HasColumnType("datetime").HasDefaultValueSql("getdate()").IsRequired();
            builder.Property(p => p.SSLPolicy).HasDefaultValue<ModuleEndpointSSLPolicy>(ModuleEndpointSSLPolicy.NoCertificate);

           
        }
    }
}
