using BTM.Domain.IPGTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration.Ipg
{
    public class IPGTransferCardDetailConfiguration : IEntityTypeConfiguration<IPGTransferCardDetail>
    {
        public void Configure(EntityTypeBuilder<IPGTransferCardDetail> builder)
        {
            #region IPGTransferCardDetail

            builder
              .HasIndex(a => new { a.TransactionId })
              .HasDatabaseName("IX_IPGTransferCard_TransactionId");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasDatabaseName("IX_IPGTransferCard_RequestId");

            builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasDatabaseName("IX_IPGTransferCard_BaseDateTime");

            builder
                .HasIndex(a => new { a.TransactionType })
                .HasDatabaseName("IX_IPGTransferCard_TransactionType");

            builder
                .HasIndex(a => new { a.ReferenceNumber })
                .HasDatabaseName("IX_IPGTransferCard_ReferenceNumber");

            builder
             .HasIndex(a => new { a.EncryptDestinationPAN })
             .HasDatabaseName("IX_IPGTransferCard_EncryptDestinationPAN");

            builder
            .HasIndex(a => new { a.HashDestinationPAN })
            .HasDatabaseName("IX_IPGTransferCard_HashDestinationPAN");

            builder
               .HasIndex(a => new { a.ReferenceNumber, a.TransactionDate, a.TransactionType })
               .HasDatabaseName("IX_IPGTransferCard_RefDateType");

            builder.ToTable("IPGTRANSFERCARDDETAILS");            
            builder.Property(p => p.TransactionId).HasColumnType("VARCHAR2").HasMaxLength(450);
            builder.Property(p => p.Message).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.RequestId).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.DesCardName).HasColumnType("VARCHAR2").HasMaxLength(250).IsUnicode();
            builder.Property(p => p.TransferFromDesc).HasColumnType("VARCHAR2").HasMaxLength(2000).IsUnicode();
            builder.Property(p => p.TransferToDesc).HasColumnType("VARCHAR2").HasMaxLength(2000).IsUnicode();
            builder.Property(p => p.ClientIp).HasColumnType("VARCHAR2").HasMaxLength(250).IsUnicode();
            builder.Property(p => p.MaskDestinationPAN).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.HashDestinationPAN).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.EncryptDestinationPAN).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.BaseDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.CreateDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.TransactionDate).HasColumnType("TIMESTAMP").HasMaxLength(6);

            #endregion
        }
    }
}
