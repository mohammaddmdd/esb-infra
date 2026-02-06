using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{
    class ThirdPartyMsgMappingConfiguration : IEntityTypeConfiguration<ThirdPartyMsgMapping>
    {
        public void Configure(EntityTypeBuilder<ThirdPartyMsgMapping> builder)
        {
            builder.HasKey(e => new { e.SourceName, e.SourceRsCode }).HasName("PK_dbo.ThirdPartyMsgMappings");
            builder.Property(P => P.SourceName).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(P => P.SourceRsCode).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.IPGRsCode).IsRequired(); 

        }
    }
}
