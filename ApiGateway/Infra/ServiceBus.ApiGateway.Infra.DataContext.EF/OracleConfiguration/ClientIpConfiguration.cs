using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{
    public class ClientIpConfiguration : IEntityTypeConfiguration<ClientIp>
    {
        public void Configure(EntityTypeBuilder<ClientIp> builder)
        {
            builder.Property(p => p.IpAddress).HasColumnType("VARCHAR2").HasMaxLength(25).IsUnicode().IsRequired();
            builder.HasIndex(i => i.IpAddress).HasDatabaseName("IX_ClientIp_IpAddress").IsUnique(false);
			builder.Property(p => p.ActiveFrom).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired(false).HasDefaultValue(null);
			builder.Property(p => p.ActiveUntil).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired(false).HasDefaultValue(null);
		}
    }
}
