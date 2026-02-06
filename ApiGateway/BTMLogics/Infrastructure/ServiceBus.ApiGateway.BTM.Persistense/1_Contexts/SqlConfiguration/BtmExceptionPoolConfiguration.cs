using BTM.Domain.Transactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
{
    public class BtmExceptionPoolConfiguration : IEntityTypeConfiguration<BtmExceptionPool>
    {
        public void Configure(EntityTypeBuilder<BtmExceptionPool> builder)
        {

            #region BtmExceptionPool

            builder.Property(p => p.Id).HasMaxLength(500);
            builder.Property(p => p.Body).HasMaxLength(5000);
            builder.Property(p => p.CorrelationID).HasMaxLength(5000);
            builder.Property(p => p.RequestId).HasMaxLength(500).IsRequired(true);
            builder.Property(p => p.Properties).HasMaxLength(5000);

            #endregion

        }
    }
}
