using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    class ThirdPartyMsgMappingConfiguration : IEntityTypeConfiguration<ThirdPartyMsgMapping>
    {
        public void Configure(EntityTypeBuilder<ThirdPartyMsgMapping> builder)
        {
            builder.HasKey(e => new { e.SourceName, e.SourceRsCode }).HasName("PK_dbo.ThirdPartyMsgMappings");
            builder.Property(P => P.SourceName).HasMaxLength(50);
            builder.Property(P => P.SourceRsCode).HasMaxLength(50);

        }
    }
}
