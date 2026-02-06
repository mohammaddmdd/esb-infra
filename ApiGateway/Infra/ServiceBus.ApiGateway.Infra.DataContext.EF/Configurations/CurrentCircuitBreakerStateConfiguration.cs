using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    public class CurrentCircuitBreakerStateConfiguration : IEntityTypeConfiguration<CurrentCircuitBreakerState>
    {
        public void Configure(EntityTypeBuilder<CurrentCircuitBreakerState> builder)
        {
            builder.Property(p => p.CircuitId).HasMaxLength(3999);
        }
    }
}
