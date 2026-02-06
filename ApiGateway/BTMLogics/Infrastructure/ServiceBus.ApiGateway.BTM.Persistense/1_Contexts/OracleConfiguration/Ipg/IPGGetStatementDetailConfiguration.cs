using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using BTM.Domain.IPGTransactions;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration.Ipg
{
    public class IPGGetStatementDetailConfiguration : IEntityTypeConfiguration<IPGGetStatementDetail>
    {
        public void Configure(EntityTypeBuilder<IPGGetStatementDetail> builder)
        {
            #region IPGGetStatementDetail

            builder
              .HasIndex(a => new { a.TransactionId })
              .HasDatabaseName("IX_IPGGetStatement_TransactionId");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasDatabaseName("IX_IPGGetStatement_RequestId");

            builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasDatabaseName("IX_IPGGetStatement_BaseDateTime");

            builder
                .HasIndex(a => new { a.TransactionType })
                .HasDatabaseName("IX_IPGGetStatement_TransactionType");

            builder
                .HasIndex(a => new { a.ReferenceNumber })
                .HasDatabaseName("IX_IPGGetStatement_ReferenceNumber");


            builder
             .HasIndex(a => new { a.EncryptCardNumber })
             .HasDatabaseName("IX_IPGGetStatement_EncryptCardNumber");

            builder
             .HasIndex(a => new { a.HashedCardNumber })
             .HasDatabaseName("IX_IPGGetStatement_HashedCardNumber");

            builder
               .HasIndex(a => new { a.ReferenceNumber, a.TransactionDate, a.TransactionType })
               .HasDatabaseName("IX_IPGGetStatement_RefDateType");

            builder.ToTable("IPGGETSTATEMENTDETAILS");
            builder.Property(p => p.TransactionId).HasColumnType("VARCHAR2").HasMaxLength(450);
            builder.Property(p => p.Message).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.RequestId).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.BaseDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.CreateDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.TransactionDate).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.ShivaCode).HasColumnType("VARCHAR2").HasMaxLength(250).IsUnicode();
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
