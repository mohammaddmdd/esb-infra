using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{
    class ClientInfoAccessConfiguration : IEntityTypeConfiguration<ClientInfoAccess>
    {
        public void Configure(EntityTypeBuilder<ClientInfoAccess> builder)
        {
            builder.ToTable("CLIENTINFOACCESSES");
            builder.Property(p => p.UserName).HasColumnType("VARCHAR2").HasMaxLength(100).IsRequired().IsUnicode();
            builder.Property(p => p.Ip).HasColumnType("VARCHAR2").HasMaxLength(50).IsRequired().IsUnicode();
            builder.Property(p => p.GateType).HasColumnType("VARCHAR2").HasMaxLength(15).IsRequired().IsUnicode();
            builder.Property(p => p.Access).HasColumnType("NCLOB").IsRequired();
        }
    }
}
