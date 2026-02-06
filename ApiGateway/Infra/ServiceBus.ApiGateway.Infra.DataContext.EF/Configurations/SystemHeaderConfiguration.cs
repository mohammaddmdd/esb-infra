using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    public class SystemHeaderConfiguration : IEntityTypeConfiguration<SystemHeader>
    {
        public void Configure(EntityTypeBuilder<SystemHeader> builder)
        {
            builder.ToTable(nameof(SystemHeader));      
        }
    }
}
