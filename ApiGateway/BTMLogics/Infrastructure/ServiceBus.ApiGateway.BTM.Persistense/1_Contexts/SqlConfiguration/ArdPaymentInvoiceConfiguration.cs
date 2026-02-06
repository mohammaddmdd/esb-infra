using BTM.Domain.ArdPayments.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
{
    public class ArdPaymentInvoiceConfiguration : IEntityTypeConfiguration<ArdPaymentInvoice>
    {
        public void Configure(EntityTypeBuilder<ArdPaymentInvoice> builder)
        {
            #region ArdPaymentInvoice

            builder
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_ArdPaymentInvoice_TransactionId");

            builder
                .HasIndex(a => new { a.TokenId })
                .HasName("IX_ArdPaymentInvoice_TokenId");

            builder
                .HasIndex(a => new { a.TransferState })
                .HasName("IX_ArdPaymentInvoice_TransferState");

            builder.ToTable("ArdPaymentInvoices", "dbo");
            builder.Property(p => p.TransactionId).HasMaxLength(450);
            builder.Property(p => p.ClientTimeStamp).HasMaxLength(50);
            builder.Property(p => p.RedirectAddress).HasMaxLength(500);
            builder.Property(p => p.SrcAccNo).HasMaxLength(50);
            builder.Property(p => p.DestAccList).HasMaxLength(4000);
            builder.Property(p => p.EscrowAccNo).HasMaxLength(50);
            builder.Property(p => p.PaymentId).HasMaxLength(500);
            builder.Property(p => p.SecondPaymentId).HasMaxLength(500);
            builder.Property(p => p.BranchUserName).HasMaxLength(50);
            builder.Property(p => p.DocNumber).HasMaxLength(500);
            builder.Property(p => p.SecondDocNumber).HasMaxLength(500);
            builder.Property(p => p.ErrorCode).HasMaxLength(50);
            builder.Property(p => p.TokenId).HasMaxLength(450);
            builder.Property(p => p.SourceComment).HasMaxLength(1000);
            builder.Property(p => p.EscrowComment).HasMaxLength(1000);

            #endregion

        }
    }
}
