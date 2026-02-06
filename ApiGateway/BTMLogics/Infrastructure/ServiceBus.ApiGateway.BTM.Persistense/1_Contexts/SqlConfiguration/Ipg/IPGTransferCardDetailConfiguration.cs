using BTM.Domain.IPGTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration.Ipg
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

            builder.Property(p => p.TransactionId).HasMaxLength(450);
            builder.Property(p => p.RequestId).HasMaxLength(500);
            builder.Property(p => p.DesCardName).HasMaxLength(250);
            builder.Property(p => p.TransferFromDesc).HasMaxLength(2000);
            builder.Property(p => p.TransferToDesc).HasMaxLength(2000);
            builder.Property(p => p.ClientIp).HasMaxLength(250);
            builder.Property(p => p.MaskDestinationPAN).HasMaxLength(50);
            builder.Property(p => p.HashDestinationPAN).HasMaxLength(500);
            builder.Property(p => p.EncryptDestinationPAN).HasMaxLength(500);

            #endregion
        }
    }
}
