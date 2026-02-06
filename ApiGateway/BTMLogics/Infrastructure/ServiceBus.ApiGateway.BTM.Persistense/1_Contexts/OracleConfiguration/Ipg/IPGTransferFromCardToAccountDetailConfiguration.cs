using BTM.Domain.IPGTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration.Ipg
{
    public class IPGTransferFromCardToAccountDetailConfiguration : IEntityTypeConfiguration<IPGTransferFromCardToAccountDetail>
    {
        public void Configure(EntityTypeBuilder<IPGTransferFromCardToAccountDetail> builder)
        {
            #region IPGTransferFromCardToAccountDetail

            builder
              .HasIndex(a => new { a.TransactionId })
              .HasDatabaseName("IX_IPGTransferFromCardToAccount_TransactionId");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasDatabaseName("IX_IPGTransferFromCardToAccount_RequestId");

            builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasDatabaseName("IX_IPGTransferFromCardToAccount_BaseDateTime");

            builder
                .HasIndex(a => new { a.TransactionType })
                .HasDatabaseName("IX_IPGTransferFromCardToAccount_TransactionType");

            builder
                .HasIndex(a => new { a.ReferenceNumber })
                .HasDatabaseName("IX_IPGTransferFromCardToAccount_ReferenceNumber");

            builder
             .HasIndex(a => new { a.EncryptCardNumber })
             .HasDatabaseName("IX_IPGTransferFromCardToAccount_EncryptDestinationPAN");

            builder
            .HasIndex(a => new { a.HashedCardNumber })
            .HasDatabaseName("IX_IPGTransferFromCardToAccount_HashDestinationPAN");

            builder
            .HasIndex(a => new { a.ShivaCode })
            .HasDatabaseName("IX_IPGTransferFromCardToAccount_ShivaCode");

            builder
               .HasIndex(a => new { a.ReferenceNumber, a.TransactionDate, a.TransactionType })
               .HasDatabaseName("IX_IPGTransferFromCardToAccount_RefDateType");

            builder.ToTable("IPGTRANSFERFROMCARDTOACCOUNTDETAILS");           
            builder.Property(p => p.TransactionId).HasColumnType("VARCHAR2").HasMaxLength(450);
            builder.Property(p => p.Message).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.RequestId).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.CardNumber).HasColumnType("VARCHAR2").HasMaxLength(250).IsUnicode();           
            builder.Property(p => p.ClientIP).HasColumnType("VARCHAR2").HasMaxLength(250).IsUnicode();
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
            builder.Property(p => p.UnqReferenceNumber).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();           
            builder.Property(p => p.ClientEmail).HasColumnType("VARCHAR2").HasMaxLength(250).IsUnicode();
            builder.Property(p => p.AppName).HasColumnType("VARCHAR2").HasMaxLength(250).IsUnicode();
            builder.Property(p => p.ClientMobileNumber).HasColumnType("VARCHAR2").HasMaxLength(20).IsUnicode();
            builder.Property(p => p.Result).HasColumnType("VARCHAR2").HasMaxLength(250).IsUnicode();
            builder.Property(p => p.DesDepositNumber).HasColumnType("VARCHAR2").HasMaxLength(250).IsUnicode();
            builder.Property(p => p.TransferFromDesc).HasColumnType("VARCHAR2").HasMaxLength(250).IsUnicode();
            builder.Property(p => p.TransferToDesc).HasColumnType("VARCHAR2").HasMaxLength(250).IsUnicode();
            builder.Property(p => p.DesDepositName).HasColumnType("VARCHAR2").HasMaxLength(250).IsUnicode();
            builder.Property(p => p.Pin2).HasColumnType("VARCHAR2").HasMaxLength(20).IsUnicode();
            builder.Property(p => p.Cvv2).HasColumnType("VARCHAR2").HasMaxLength(20).IsUnicode();
            builder.Property(p => p.ExpireMonth).HasColumnType("VARCHAR2").HasMaxLength(20).IsUnicode();
            builder.Property(p => p.ExpireYear).HasColumnType("VARCHAR2").HasMaxLength(20).IsUnicode();

            #endregion
        }
    }
}
