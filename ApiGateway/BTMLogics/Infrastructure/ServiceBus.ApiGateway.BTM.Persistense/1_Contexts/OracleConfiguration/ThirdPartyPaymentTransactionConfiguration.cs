using BTM.Domain.ThirdPartyPaymentTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration
{
    public class ThirdPartyPaymentTransactionConfiguration : IEntityTypeConfiguration<ThirdPartyPaymentTransaction>
    {
        public void Configure(EntityTypeBuilder<ThirdPartyPaymentTransaction> builder)
        {

            #region ThirdPartyPayment

            #region Indexes

            builder
              .HasIndex(a => new { a.TransactionId })
              .HasDatabaseName("IX_ThirdPartyPaymentTransaction_TransactionId");


            builder
               .HasIndex(a => new { a.IsSuccess })
               .HasDatabaseName("IX_ThirdPartyPaymentTransaction_IsSuccess");


            builder
               .HasIndex(a => new { a.TransactionType })
               .HasDatabaseName("IX_ThirdPartyPaymentTransaction_TransactionType");


            builder
               .HasIndex(a => new { a.RequestId })
               .HasDatabaseName("IX_ThirdPartyPaymentTransaction_RequestId");


            builder
               .HasIndex(a => new { a.BaseDateTime })
               .HasDatabaseName("IX_ThirdPartyPaymentTransaction_BaseDateTime");


            builder
               .HasIndex(a => new { a.TransactionDate })
               .HasDatabaseName("IX_ThirdPartyPaymentTransaction_TransactionDate");


            builder
               .HasIndex(a => new { a.CreateDateTime })
               .HasDatabaseName("IX_ThirdPartyPaymentTransaction_CreateDateTime");


            builder
               .HasIndex(a => new { a.InsertDate })
               .HasDatabaseName("IX_ThirdPartyPaymentTransaction_InsertDate");


            builder
               .HasIndex(a => new { a.RsCode })
               .HasDatabaseName("IX_ThirdPartyPaymentTransaction_RsCode");


            builder
               .HasIndex(a => new { a.ReferenceNumber })
               .HasDatabaseName("IX_ThirdPartyPaymentTransaction_ReferenceNumber");


            builder
               .HasIndex(a => new { a.SeqNumber })
               .HasDatabaseName("IX_ThirdPartyPaymentTransaction_SeqNumber");


            #endregion

            builder.ToTable("THIRDPARTYPAYMENTTRANSACTIONS");
            builder.Property(p => p.TransactionId).HasColumnType("VARCHAR2").HasMaxLength(450);
            builder.Property(p => p.Message).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.RequestId).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.HashCardNumber).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.EncryptCardNumber).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.MaskCardNumber).HasColumnType("VARCHAR2").HasMaxLength(30).IsUnicode();
            builder.Property(p => p.Email).HasColumnType("VARCHAR2").HasMaxLength(400).IsUnicode();
            builder.Property(p => p.ClientIP).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.Terminal).HasColumnType("VARCHAR2").HasMaxLength(100).IsUnicode();
            builder.Property(p => p.CardHolderMobileNo).HasColumnType("VARCHAR2").HasMaxLength(100).IsUnicode();
            builder.Property(p => p.AppName).HasColumnType("VARCHAR2").HasMaxLength(1000).IsUnicode();
            builder.Property(p => p.CompanyName).HasColumnType("VARCHAR2").HasMaxLength(100).IsUnicode();
            builder.Property(p => p.SeqNumber).HasColumnType("VARCHAR2").HasMaxLength(100).IsUnicode();
            builder.Property(p => p.ReferenceNumber).HasColumnType("VARCHAR2").HasMaxLength(100).IsUnicode();
            builder.Property(p => p.ErrorCode).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.EndPointAddress).HasColumnType("VARCHAR2").HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasColumnType("VARCHAR2").HasMaxLength(25);
            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.BaseDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.CreateDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.TransactionDate).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.TransDate).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.Amount).HasColumnType("NUMBER(18,2)");

            #endregion

        }
    }
}
