using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{
    public class TransactionIdsConfiguration : IEntityTypeConfiguration<TransactionId>
    {
        public void Configure(EntityTypeBuilder<TransactionId> builder)
        {
            //builder.ToTable("TransactionIds");
            builder.Property(p => p.Id).HasColumnType("VARCHAR2").HasMaxLength(128).IsUnicode();

        }
    }
}