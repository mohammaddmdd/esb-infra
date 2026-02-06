using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{
    public class CircuitbreakeStateChangeHistoryConfiguration : IEntityTypeConfiguration<CircuitbreakeStateChangeHistory>
    {
        public void Configure(EntityTypeBuilder<CircuitbreakeStateChangeHistory> builder)
        {
            builder.HasKey(p => p.Id).HasName("PK_dbo.CircuitbreakeStateChangeHistorys");
            builder.Property(p => p.CircuiteId).HasColumnType("VARCHAR2").HasMaxLength(2000);
            builder.Property(p => p.CircuitState).HasColumnType("NCLOB");
            builder.Property(p => p.CircuitBreaker).HasColumnType("NCLOB");
            builder.Property(p => p.ReporterNodeId).HasColumnType("NCLOB");
            builder.Property(p => p.FailureContent).HasColumnType("NCLOB");
            builder.Property(p => p.FailureCode).HasColumnType("NCLOB");
            builder.Property(p => p.LastChangeState).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();

        }
    }
}
