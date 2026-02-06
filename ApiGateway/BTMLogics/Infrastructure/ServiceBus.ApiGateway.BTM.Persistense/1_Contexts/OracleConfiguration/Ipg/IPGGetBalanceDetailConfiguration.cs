using BTM.Domain.IPGTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration.Ipg
{
    public class IPGGetBalanceDetailConfiguration : IEntityTypeConfiguration<IPGGetBalanceDetail>
    {
        public void Configure(EntityTypeBuilder<IPGGetBalanceDetail> builder)
        {
            #region IPGGetBalanceDetail

            builder
              .HasIndex(a => new { a.TransactionId })
              .HasDatabaseName("IX_IPGGetBalance_TransactionId");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasDatabaseName("IX_IPGGetBalance_RequestId");

            builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasDatabaseName("IX_IPGGetBalance_BaseDateTime");

            builder
                .HasIndex(a => new { a.TransactionType })
                .HasDatabaseName("IX_IPGGetBalance_TransactionType");

            builder
                .HasIndex(a => new { a.ReferenceNumber })
                .HasDatabaseName("IX_IPGGetBalance_ReferenceNumber");


            builder
             .HasIndex(a => new { a.EncryptCardNumber })
             .HasDatabaseName("IX_IPGGetBalance_EncryptCardNumber");

            builder
             .HasIndex(a => new { a.HashedCardNumber })
             .HasDatabaseName("IX_IPGGetBalance_HashedCardNumber");

            builder
               .HasIndex(a => new { a.ReferenceNumber, a.TransactionDate, a.TransactionType })
               .HasDatabaseName("IX_IPGGetBalance_RefDateType");

            builder.ToTable("IPGGETBALANCEDETAILS");
            builder.Property(p => p.TransactionId).HasColumnType("VARCHAR2").HasMaxLength(450);
            builder.Property(p => p.Message).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.RequestId).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.BaseDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.CreateDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.TransactionDate).HasColumnType("TIMESTAMP").HasMaxLength(6);



            builder.Property(p => p.CardNumber).HasColumnType("VARCHAR2").HasMaxLength(250).IsUnicode();
            builder.Property(p => p.ClientIP).HasColumnType("VARCHAR2").HasMaxLength(250).IsUnicode();
            builder.Property(p => p.MaskedCardNumber).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.HashedCardNumber).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.EncryptCardNumber).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.EndPointAddress).HasColumnType("VARCHAR2").HasMaxLength(250).IsUnicode();
            builder.Property(p => p.DestinationZone).HasColumnType("VARCHAR2").HasMaxLength(25).IsUnicode();
            builder.Property(p => p.UnqReferenceNumber).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.ClientEmail).HasColumnType("VARCHAR2").HasMaxLength(250).IsUnicode();
            builder.Property(p => p.AppName).HasColumnType("VARCHAR2").HasMaxLength(250).IsUnicode();
            builder.Property(p => p.ClientMobileNumber).HasColumnType("VARCHAR2").HasMaxLength(20).IsUnicode();
            builder.Property(p => p.Result).HasMaxLength(250).IsUnicode();

            #endregion
        }
    }
}


//using BTM.Domain.IPGTransactions;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.EntityFrameworkCore.Metadata.Builders;

//namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration.Ipg
//{
//    public class IPGGetBalanceDetailConfiguration : IEntityTypeConfiguration<IPGGetBalanceDetail>
//    {
//        public void Configure(EntityTypeBuilder<IPGGetBalanceDetail> builder)
//        {
//            #region IPGGetBalanceDetail

//            builder
//                .HasIndex(a => new { a.TransactionId })
//                .HasDatabaseName("IX_IPGTransaction_TransactionId");

//            builder
//                .HasIndex(a => new { a.RequestId })
//                .HasDatabaseName("IX_IPGTransaction_RequestId");

//            builder
//                .HasIndex(a => new { a.BaseDateTime })
//                .HasDatabaseName("IX_IPGTransaction_BaseDateTime");

//            builder
//                .HasIndex(a => new { a.TransactionType })
//                .HasDatabaseName("IX_IPGTransaction_TransactionType");

//            builder
//             .HasIndex(a => new { a.EncryptCardNumber })
//             .HasDatabaseName("IX_IPGTransaction_EncryptDestinationPAN");

//            builder
//            .HasIndex(a => new { a.HashedCardNumber })
//            .HasDatabaseName("IX_IPGTransaction_HashDestinationPAN");

//            builder
//                .HasIndex(a => new { a.ReferenceNumber })
//                .HasDatabaseName("IX_IPGTransaction_ReferenceNumber");

//            builder
//               .HasIndex(a => new { a.ReferenceNumber, a.TransactionDate, a.TransactionType })
//               .HasDatabaseName("IX_IPGTransaction_RefDateType");

//            builder.ToTable("IPGGETBALANCEDETAILS");
//            builder.Property(p => p.TransactionId).HasMaxLength(450).IsUnicode();
//            builder.Property(p => p.Message).HasColumnType("NCLOB").IsUnicode();
//            builder.Property(p => p.RequestId).HasMaxLength(500).IsUnicode();
//            builder.Property(p => p.CardNumber).HasMaxLength(250).IsUnicode();
//            builder.Property(p => p.ClientIP).HasMaxLength(250).IsUnicode();
//            builder.Property(p => p.MaskedCardNumber).HasMaxLength(50).IsUnicode();
//            builder.Property(p => p.HashedCardNumber).HasMaxLength(500).IsUnicode();
//            builder.Property(p => p.EncryptCardNumber).HasMaxLength(500).IsUnicode();
//            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
//            builder.Property(p => p.BaseDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);
//            builder.Property(p => p.CreateDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
//            builder.Property(p => p.TransactionDate).HasColumnType("TIMESTAMP").HasMaxLength(6);
//            builder.Property(p => p.EndPointAddress).HasMaxLength(250).IsUnicode();
//            builder.Property(p => p.DestinationZone).HasMaxLength(25).IsUnicode();
//            builder.Property(p => p.UnqReferenceNumber).HasMaxLength(500).IsUnicode();
//            builder.Property(p => p.ClientEmail).HasMaxLength(250).IsUnicode();
//            builder.Property(p => p.AppName).HasMaxLength(250).IsUnicode();
//            builder.Property(p => p.ClientMobileNumber).HasMaxLength(20).IsUnicode();
//            builder.Property(p => p.Result).HasMaxLength(250).IsUnicode();

//            #endregion
//        }
//    }
//}
