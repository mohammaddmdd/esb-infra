using BTM.Domain.IPGTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration.Ipg
{
    public class IPGBillPaymentDetailConfiguration : IEntityTypeConfiguration<IPGBillPaymentDetail>
    {
        public void Configure(EntityTypeBuilder<IPGBillPaymentDetail> builder)
        {
            #region IPGBillPaymentDetail

            builder
              .HasIndex(a => new { a.TransactionId })
              .HasDatabaseName("IX_IPGBillPayment_TransactionId");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasDatabaseName("IX_IPGBillPayment_RequestId");

            builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasDatabaseName("IX_IPGBillPayment_BaseDateTime");

            builder
                .HasIndex(a => new { a.TransactionType })
                .HasDatabaseName("IX_IPGBillPayment_TransactionType");

            builder
                .HasIndex(a => new { a.ReferenceNumber })
                .HasDatabaseName("IX_IPGBillPayment_ReferenceNumber");

            builder
             .HasIndex(a => new { a.EncryptCardNumber })
             .HasDatabaseName("IX_IPGBillPayment_EncryptDestinationPAN");

            builder
            .HasIndex(a => new { a.HashedCardNumber })
            .HasDatabaseName("IX_IPGBillPayment_HashDestinationPAN");

            builder
            .HasIndex(a => new { a.ShivaCode })
            .HasDatabaseName("IX_IPGBillPayment_ShivaCode");

            builder
               .HasIndex(a => new { a.ReferenceNumber, a.TransactionDate, a.TransactionType })
               .HasDatabaseName("IX_IPGBillPayment_RefDateType");
            
            builder.Property(p => p.TransactionId).HasMaxLength(450);
            builder.Property(p => p.RequestId).HasMaxLength(500);
            builder.Property(p => p.Message).HasMaxLength(4000);
            builder.Property(p => p.CardNumber).HasMaxLength(20);            
            builder.Property(p => p.ClientIP).HasMaxLength(25);
            builder.Property(p => p.MaskedCardNumber).HasMaxLength(50);
            builder.Property(p => p.HashedCardNumber).HasMaxLength(500);
            builder.Property(p => p.EncryptCardNumber).HasMaxLength(500);           
            builder.Property(p => p.EndPointAddress).HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasMaxLength(25);
            builder.Property(p => p.UnqReferenceNumber).HasMaxLength(150);
            builder.Property(p => p.ShivaCode).HasMaxLength(150);
            builder.Property(p => p.ClientEmail).HasMaxLength(150);
            builder.Property(p => p.AppName).HasMaxLength(150);
            builder.Property(p => p.ClientMobileNumber).HasMaxLength(20);
            builder.Property(p => p.Result).HasMaxLength(250);                       
            builder.Property(p => p.Pin2).HasMaxLength(20);
            builder.Property(p => p.Cvv2).HasMaxLength(20);
            builder.Property(p => p.ExpireMonth).HasMaxLength(20);
            builder.Property(p => p.ExpireYear).HasMaxLength(20);
            builder.Property(p => p.Track2).HasMaxLength(150);
            builder.Property(p => p.PinBlock).HasMaxLength(150);
            builder.Property(p => p.BillIdentification).HasMaxLength(150);
            builder.Property(p => p.PaymentIdentification).HasMaxLength(150);            
            #endregion
        }
    }
}
