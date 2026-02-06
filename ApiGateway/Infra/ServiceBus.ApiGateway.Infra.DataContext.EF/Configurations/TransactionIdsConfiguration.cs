using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    public class TransactionIdsConfiguration : IEntityTypeConfiguration<TransactionId>
    {
        public void Configure(EntityTypeBuilder<TransactionId> builder)
        {
            builder.ToTable("TransactionIds");
            builder.Property(p => p.Id).HasMaxLength(128); 

        }
    }
}