using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    class ReferenceNumberConfiguration : IEntityTypeConfiguration<ReferenceNumber>
    {
        public void Configure(EntityTypeBuilder<ReferenceNumber> builder)
        {

            builder.Property(p => p.InsertDate).HasColumnType("datetime").IsRequired();

        }
    }
}