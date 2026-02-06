using BTM.Domain.ArdPayments.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration
{
    public class ArdPaymentInvoiceItemConfiguration : IEntityTypeConfiguration<ArdPaymentInvoiceItem>
    {
        public void Configure(EntityTypeBuilder<ArdPaymentInvoiceItem> builder)
        {
            #region ArdPaymentInvoiceItem

            builder.ToTable("ARDPAYMENTINVOICEITEMS", "DBO");
            builder.Property(p => p.DestinationAccountNumber).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.DestinationComment).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.EscrowAccountNumber).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.EscrowComment).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.PaymentId).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.CreatedAt).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.UpdatedAt).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();

            #endregion

        }
    }
}
