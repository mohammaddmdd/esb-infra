using BTM.Domain.IPGTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration.Ipg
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

            builder.ToTable("IPGBILLPAYMENTDETAILS");           
            builder.Property(p => p.TransactionId).HasColumnType("VARCHAR2").HasMaxLength(450);
            builder.Property(p => p.Message).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.RequestId).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.CardNumber).HasColumnType("VARCHAR2").HasMaxLength(25).IsUnicode();           
            builder.Property(p => p.ClientIP).HasColumnType("VARCHAR2").HasMaxLength(25).IsUnicode();
            builder.Property(p => p.MaskedCardNumber).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.HashedCardNumber).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.EncryptCardNumber).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.BaseDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.CreateDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.TransactionDate).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.ShivaCode).HasColumnType("VARCHAR2").HasMaxLength(250).IsUnicode();                                              
            builder.Property(p => p.EndPointAddress).HasColumnType("VARCHAR2").HasMaxLength(250).IsUnicode();
            builder.Property(p => p.DestinationZone).HasColumnType("VARCHAR2").HasMaxLength(25).IsUnicode();
            builder.Property(p => p.UnqReferenceNumber).HasColumnType("VARCHAR2").HasMaxLength(150).IsUnicode();           
            builder.Property(p => p.ClientEmail).HasColumnType("VARCHAR2").HasMaxLength(150).IsUnicode();
            builder.Property(p => p.AppName).HasColumnType("VARCHAR2").HasMaxLength(150).IsUnicode();
            builder.Property(p => p.ClientMobileNumber).HasColumnType("VARCHAR2").HasMaxLength(20).IsUnicode();
            builder.Property(p => p.Result).HasColumnType("VARCHAR2").HasMaxLength(150).IsUnicode();           
            builder.Property(p => p.Pin2).HasColumnType("VARCHAR2").HasMaxLength(20).IsUnicode();
            builder.Property(p => p.Cvv2).HasColumnType("VARCHAR2").HasMaxLength(20).IsUnicode();
            builder.Property(p => p.ExpireMonth).HasColumnType("VARCHAR2").HasMaxLength(20).IsUnicode();
            builder.Property(p => p.ExpireYear).HasColumnType("VARCHAR2").HasMaxLength(20).IsUnicode();
            builder.Property(p => p.Track2).HasColumnType("VARCHAR2").HasMaxLength(150).IsUnicode();
            builder.Property(p => p.PinBlock).HasColumnType("VARCHAR2").HasMaxLength(150);
            builder.Property(p => p.BillIdentification).HasColumnType("VARCHAR2").HasMaxLength(150);
            builder.Property(p => p.PaymentIdentification).HasColumnType("VARCHAR2").HasMaxLength(150);            

            #endregion
        }
    }
}
