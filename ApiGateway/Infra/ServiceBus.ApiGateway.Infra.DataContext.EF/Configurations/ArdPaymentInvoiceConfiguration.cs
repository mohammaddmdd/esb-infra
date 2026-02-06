using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    class ArdPaymentInvoiceConfiguration : IEntityTypeConfiguration<ArdPaymentInvoice>
    {
        public void Configure(EntityTypeBuilder<ArdPaymentInvoice> builder)
        {
            builder.Property(p => p.ClientTimeStamp).IsUnicode().HasMaxLength(50);
            builder.Property(p => p.RedirectAddress).IsUnicode().HasMaxLength(200);
            builder.Property(p => p.SrcAccNo).IsUnicode().HasMaxLength(50);
            builder.Property(p => p.DestAccList).IsUnicode().HasMaxLength(2000);
            builder.Property(p => p.EscrowAccNo).IsUnicode().HasMaxLength(50);
            builder.Property(p => p.PaymentId).IsUnicode().HasMaxLength(50);
            builder.Property(p => p.SecondPaymentId).IsUnicode().HasMaxLength(50);
            builder.Property(p => p.BranchUserName).IsUnicode().HasMaxLength(50);
            builder.Property(p => p.DocNumber).IsUnicode().HasMaxLength(50);
            builder.Property(p => p.SecondDocNumber).IsUnicode().HasMaxLength(50);
            builder.Property(p => p.ErrorCode).IsUnicode().HasMaxLength(50);
            builder.Property(p => p.TokenId).IsUnicode().HasMaxLength(50);
            builder.Property(p => p.SourceComment).IsUnicode().HasMaxLength(50);
            builder.Property(p => p.EscrowComment).IsUnicode().HasMaxLength(50);
        }
    }
}
