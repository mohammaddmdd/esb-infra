using BTM.Domain.ArdPayments.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration
{
    public class ArdPaymentInvoiceConfiguration : IEntityTypeConfiguration<ArdPaymentInvoice>
    {
        public void Configure(EntityTypeBuilder<ArdPaymentInvoice> builder)
        {
            #region ArdPaymentInvoice

           builder.ToTable("ARDPAYMENTINVOICES", "DBO");
           builder
                .HasIndex(a => new { a.TransactionId })
                .HasDatabaseName("IX_ArdPaymentInvoice_TransactionId");

           builder
                .HasIndex(a => new { a.TokenId })
                .HasDatabaseName("IX_ArdPaymentInvoice_TokenId");

           builder
                .HasIndex(a => new { a.TransferState })
                .HasDatabaseName("IX_ArdPaymentInvoice_TransferState");

           builder.Property(p => p.TransactionId).HasColumnType("VARCHAR2").HasMaxLength(450);
           builder.Property(p => p.ClientTimeStamp).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
           builder.Property(p => p.RedirectAddress).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
           builder.Property(p => p.SrcAccNo).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
           builder.Property(p => p.DestAccList).HasColumnType("NCLOB").IsUnicode();
           builder.Property(p => p.EscrowAccNo).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
           builder.Property(p => p.PaymentId).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
           builder.Property(p => p.SecondPaymentId).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
           builder.Property(p => p.BranchUserName).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
           builder.Property(p => p.DocNumber).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
           builder.Property(p => p.SecondDocNumber).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
           builder.Property(p => p.ErrorCode).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
           builder.Property(p => p.TokenId).HasColumnType("VARCHAR2").HasMaxLength(450).IsUnicode();
           builder.Property(p => p.SourceComment).HasColumnType("VARCHAR2").HasMaxLength(1000).IsUnicode();
           builder.Property(p => p.EscrowComment).HasColumnType("VARCHAR2").HasMaxLength(1000).IsUnicode();
           builder.Property(p => p.TokenExpDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
           builder.Property(p => p.CreatedAt).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
           builder.Property(p => p.UpdatedAt).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
           builder.Property(p => p.ExpirationTime).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
           builder.Property(p => p.ExpirationMessageDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);

            #endregion

        }
    }
}
