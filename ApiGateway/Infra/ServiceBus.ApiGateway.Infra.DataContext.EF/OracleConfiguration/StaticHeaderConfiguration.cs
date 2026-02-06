using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{
    public class StaticHeaderConfiguration : IEntityTypeConfiguration<StaticHeader>
    {
        public void Configure(EntityTypeBuilder<StaticHeader> builder)
        {
            builder.ToTable("STATICHEADER");
            builder.Property(p => p.Value).HasColumnType("VARCHAR2").HasMaxLength(2000);
        }
    }
}