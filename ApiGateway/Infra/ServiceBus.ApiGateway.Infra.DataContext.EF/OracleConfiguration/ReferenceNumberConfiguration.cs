using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{
    class ReferenceNumberConfiguration : IEntityTypeConfiguration<ReferenceNumber>
    {
        public void Configure(EntityTypeBuilder<ReferenceNumber> builder)
        {
            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
        }
    }
}