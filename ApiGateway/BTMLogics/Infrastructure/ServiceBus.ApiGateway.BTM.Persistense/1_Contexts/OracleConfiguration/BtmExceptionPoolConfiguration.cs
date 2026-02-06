using BTM.Domain.Transactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration
{
    public class BtmExceptionPoolConfiguration : IEntityTypeConfiguration<BtmExceptionPool>
    {
        public void Configure(EntityTypeBuilder<BtmExceptionPool> builder)
        {

            #region BtmExceptionPool

            builder.ToTable("BTMEXCEPTIONPOOLS");
            builder.Property(p => p.Id).HasColumnType("VARCHAR2").HasMaxLength(500);
            builder.Property(p => p.Body).HasColumnType("NCLOB");
            builder.Property(p => p.CorrelationID).HasColumnType("NCLOB");
            builder.Property(p => p.RequestId).HasColumnType("VARCHAR2").HasMaxLength(500).IsRequired(true);
            builder.Property(p => p.Properties).HasColumnType("NCLOB");
            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();

            #endregion

        }
    }
}
