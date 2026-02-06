using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{
    public class CurrentCircuitBreakerStateConfiguration : IEntityTypeConfiguration<CurrentCircuitBreakerState>
    {
        public void Configure(EntityTypeBuilder<CurrentCircuitBreakerState> builder)
        {
            builder.HasKey(p => p.Id).HasName("PK_dbo.CurrentCircuitBreakerStates");

            builder.Property(p => p.CircuitId).HasColumnType("VARCHAR2").HasMaxLength(2000);
            builder.Property(p => p.BrokenMediator).HasColumnType("NCLOB");
            builder.Property(p => p.ReporterNodeId).HasColumnType("NCLOB");
            builder.Property(p => p.CircuitState).HasColumnType("NCLOB");
            builder.Property(p => p.FailureCode).HasColumnType("NCLOB");
            builder.Property(p => p.FailureContent).HasColumnType("NCLOB");
            builder.Property(p => p.LastUpdateDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.CreationDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);

        }
    }
}
