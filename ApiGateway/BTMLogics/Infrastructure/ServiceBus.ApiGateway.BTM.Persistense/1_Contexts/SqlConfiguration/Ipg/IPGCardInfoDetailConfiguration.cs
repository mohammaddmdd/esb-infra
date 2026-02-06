using BTM.Domain.IPGTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration.Ipg
{
    public class IPGCardInfoDetailConfiguration : IEntityTypeConfiguration<IPGCardInfoDetail>
    {
        public void Configure(EntityTypeBuilder<IPGCardInfoDetail> builder)
        {
            #region IPGCardInfoDetail

            builder
                .HasIndex(a => new { a.TransactionId })
                .HasDatabaseName("IX_IPGCardInfoDetail_TransactionId");          

            builder
                .HasIndex(a => new { a.RequestId })
                .HasDatabaseName("IX_IPGCardInfoDetail_RequestId");

            builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasDatabaseName("IX_IPGCardInfoDetail_BaseDateTime");

            builder
                .HasIndex(a => new { a.TransactionType })
                .HasDatabaseName("IX_IPGCardInfoDetail_TransactionType");          

            builder
                .HasIndex(a => new { a.ReferenceNumber })
                .HasDatabaseName("IX_IPGCardInfoDetail_ReferenceNumber");
            
            builder
             .HasIndex(a => new { a.EncryptDestinationPAN })
             .HasDatabaseName("IX_IPGCardInfoDetail_EncryptDestinationPAN");

            builder
            .HasIndex(a => new { a.HashDestinationPAN })
            .HasDatabaseName("IX_IPGCardInfoDetail_HashDestinationPAN");

            builder
               .HasIndex(a => new { a.ReferenceNumber, a.TransactionDate, a.TransactionType })
               .HasDatabaseName("IX_IPGCardInfoDetail_RefDateType");
 
            builder.Property(p => p.TransactionId).HasMaxLength(450);            
            builder.Property(p => p.RequestId).HasMaxLength(500);
            builder.Property(p => p.Email).HasMaxLength(250);
            builder.Property(p => p.AppName).HasMaxLength(250);
            builder.Property(p => p.PhoneNumber).HasMaxLength(20);
            builder.Property(p => p.UserAgent).HasMaxLength(250);
            builder.Property(p => p.DeviceId).HasMaxLength(250);
            builder.Property(p => p.Platform).HasMaxLength(250);
            builder.Property(p => p.ClientIp).HasMaxLength(250);
            builder.Property(p => p.MaskDestinationPAN).HasMaxLength(50);
            builder.Property(p => p.HashDestinationPAN).HasMaxLength(500);
            builder.Property(p => p.EncryptDestinationPAN).HasMaxLength(500);

            #endregion
        }
    }
}
