using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    public class ClientBusinessRuleAccessConfiguration : IEntityTypeConfiguration<ClientBusinessRuleAccess>
    {
        public void Configure(EntityTypeBuilder<ClientBusinessRuleAccess> builder)
        {
            builder.HasKey(p => p.Id).HasName("PK_dbo.ClientBusinessRuleAccesses");
            builder.Property(p => p.ParentId).IsRequired();
            builder.Property(p => p.ChildId).IsRequired();
            builder.Property(p => p.CanRead).IsRequired();
            builder.Property(p => p.CanCreate).IsRequired();
            builder.Property(p => p.CanUpdate).IsRequired();
            builder.Property(p => p.CanUpdateMetaData).IsRequired();
            builder.Property(p => p.CanDelete).IsRequired();

        }
    }
}
