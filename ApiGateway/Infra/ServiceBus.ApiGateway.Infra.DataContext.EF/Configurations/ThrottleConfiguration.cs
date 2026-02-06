using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    public class ThrottleConfiguration : IEntityTypeConfiguration<Throttle>
    {
        public void Configure(EntityTypeBuilder<Throttle> builder)
        {
            builder.HasKey(p => p.Id).HasName("PK_dbo.Throttles");

            builder.Property(p => p.Id).HasDefaultValueSql("NEWSEQUENTIALID()");
        }
    }
}
