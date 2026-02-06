using BTM.Domain.ArdPayments.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
{
    public class ArdTransactionItemConfiguration : IEntityTypeConfiguration<ArdTransactionItem>
    {
        public void Configure(EntityTypeBuilder<ArdTransactionItem> builder)
        {

        }
    }
}
