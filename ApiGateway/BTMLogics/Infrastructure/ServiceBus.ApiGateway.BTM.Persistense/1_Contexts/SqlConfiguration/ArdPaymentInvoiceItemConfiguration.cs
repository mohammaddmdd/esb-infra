using BTM.Domain.ArdPayments.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
{
    public class ArdPaymentInvoiceItemConfiguration : IEntityTypeConfiguration<ArdPaymentInvoiceItem>
    {
        public void Configure(EntityTypeBuilder<ArdPaymentInvoiceItem> builder)
        {
            builder.ToTable("ArdPaymentInvoiceItems", "dbo");
        }
    }
}
