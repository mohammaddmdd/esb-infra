using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    public class ClientIpConfiguration : IEntityTypeConfiguration<ClientIp>
    {
        public void Configure(EntityTypeBuilder<ClientIp> builder)
        {
            builder.Property(p => p.IpAddress)
                .HasMaxLength(25)
                .IsRequired();
            builder.HasIndex(i => i.IpAddress).HasDatabaseName("IX_ClientIp_IpAddress").IsUnique(false);
			builder.Property(p => p.ActiveFrom).HasColumnType("datetime");
			builder.Property(p => p.ActiveUntil).HasColumnType("datetime");
		}
    }
}
