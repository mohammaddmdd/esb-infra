using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using BTM.Domain.IPGTransactions;
using System;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration.Ipg
{
    public class IPGGetAccountInformationConfiguration : IEntityTypeConfiguration<IPGGetAccountInformationDetail>
    {
        public void Configure(EntityTypeBuilder<IPGGetAccountInformationDetail> builder)
        {
            #region IPGGetAccountInformationDetail

            builder
             .HasIndex(a => new { a.TransactionId })
             .HasDatabaseName("IX_IPGGetAccountInformation_TransactionId");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasDatabaseName("IX_IPGGetAccountInformation_RequestId");

            builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasDatabaseName("IX_IPGGetAccountInformation_BaseDateTime");

            builder
                .HasIndex(a => new { a.TransactionType })
                .HasDatabaseName("IX_IPGGetAccountInformation_TransactionType");

            builder
                .HasIndex(a => new { a.ReferenceNumber })
                .HasDatabaseName("IX_IPGGetAccountInformation_ReferenceNumber");


            builder
             .HasIndex(a => new { a.EncryptCardNumber })
             .HasDatabaseName("IX_IPGGetAccountInformation_EncryptCardNumber");

            builder
             .HasIndex(a => new { a.HashedCardNumber })
             .HasDatabaseName("IX_IPGGetAccountInformation_HashedCardNumber");

            builder
            .HasIndex(a => new { a.ShivaCode })
            .HasDatabaseName("IX_IPGGetAccountInformation_ShivaCode");

            builder
            .HasIndex(a => new { a.DestinationAccountNumber })
            .HasDatabaseName("IX_IPGGetAccountInformation_DestinationAccountNumber");

            builder
               .HasIndex(a => new { a.ReferenceNumber, a.TransactionDate, a.TransactionType })
               .HasDatabaseName("IX_IPGGetAccountInformation_RefDateType");

            builder.ToTable("IPGGETACCOUNTINFORMATIONDETAILS");
            builder.Property(p => p.TransactionId).HasColumnType("VARCHAR2").HasMaxLength(450);
            builder.Property(p => p.Message).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.RequestId).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.BaseDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.CreateDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.TransactionDate).HasColumnType("TIMESTAMP").HasMaxLength(6);


            builder.Property(p => p.ShivaCode).HasColumnType("VARCHAR2").HasMaxLength(250).IsUnicode();
            builder.Property(p => p.DestinationAccountNumber).HasColumnType("VARCHAR2").HasMaxLength(250).IsUnicode();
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
