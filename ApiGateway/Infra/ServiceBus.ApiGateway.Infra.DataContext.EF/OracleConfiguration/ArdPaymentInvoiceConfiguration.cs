using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{
    class ArdPaymentInvoiceConfiguration : IEntityTypeConfiguration<ArdPaymentInvoice>
    {
        public void Configure(EntityTypeBuilder<ArdPaymentInvoice> builder)
        {
            builder.Property(p => p.ClientTimeStamp).HasColumnType("VARCHAR2").IsUnicode().HasMaxLength(50);
            builder.Property(p => p.RedirectAddress).HasColumnType("VARCHAR2").IsUnicode().HasMaxLength(200);
            builder.Property(p => p.SrcAccNo).HasColumnType("VARCHAR2").IsUnicode().HasMaxLength(50);
            builder.Property(p => p.DestAccList).HasColumnType("VARCHAR2").IsUnicode().HasMaxLength(2000);
            builder.Property(p => p.EscrowAccNo).HasColumnType("VARCHAR2").IsUnicode().HasMaxLength(50);
            builder.Property(p => p.PaymentId).HasColumnType("VARCHAR2").IsUnicode().HasMaxLength(50);
            builder.Property(p => p.SecondPaymentId).HasColumnType("VARCHAR2").IsUnicode().HasMaxLength(50);
            builder.Property(p => p.BranchUserName).HasColumnType("VARCHAR2").IsUnicode().HasMaxLength(50);
            builder.Property(p => p.DocNumber).HasColumnType("VARCHAR2").IsUnicode().HasMaxLength(50);
            builder.Property(p => p.SecondDocNumber).HasColumnType("VARCHAR2").IsUnicode().HasMaxLength(50);
            builder.Property(p => p.ErrorCode).HasColumnType("VARCHAR2").IsUnicode().HasMaxLength(50);
            builder.Property(p => p.TokenId).HasColumnType("VARCHAR2").IsUnicode().HasMaxLength(50);
            builder.Property(p => p.SourceComment).HasColumnType("VARCHAR2").IsUnicode().HasMaxLength(50);
            builder.Property(p => p.EscrowComment).HasColumnType("VARCHAR2").IsUnicode().HasMaxLength(50);
        }
    }
}
