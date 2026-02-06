using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    public class CircuitbreakeStateChangeHistoryConfiguration : IEntityTypeConfiguration<CircuitbreakeStateChangeHistory>
    {
        public void Configure(EntityTypeBuilder<CircuitbreakeStateChangeHistory> builder)
        {
            builder.HasKey(p => p.Id).HasName("PK_dbo.CircuitbreakeStateChangeHistorys");

            builder.Property(p => p.Id).HasDefaultValueSql("NEWSEQUENTIALID()");

            builder.Property(p => p.CircuiteId).HasMaxLength(3999);

        }
    }
}
