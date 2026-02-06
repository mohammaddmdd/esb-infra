using BTM.Domain.IPGTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration.Ipg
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
             .HasDatabaseName("IX_IPGGetBalance_EncryptDestinationPAN");

            builder
            .HasIndex(a => new { a.HashedCardNumber })
            .HasDatabaseName("IX_IPGGetBalance_HashDestinationPAN");

            builder
               .HasIndex(a => new { a.ReferenceNumber, a.TransactionDate, a.TransactionType })
               .HasDatabaseName("IX_IPGGetBalance_RefDateType");

            builder.Property(p => p.TransactionId).HasMaxLength(450);
            builder.Property(p => p.RequestId).HasMaxLength(500);
            builder.Property(p => p.Message).HasMaxLength(4000);
            builder.Property(p => p.CardNumber).HasMaxLength(250);
            builder.Property(p => p.ClientEmail).HasMaxLength(250);
            builder.Property(p => p.ClientIP).HasMaxLength(250);
            builder.Property(p => p.MaskedCardNumber).HasMaxLength(50);
            builder.Property(p => p.HashedCardNumber).HasMaxLength(500);
            builder.Property(p => p.EncryptCardNumber).HasMaxLength(500);
            builder.Property(p => p.EndPointAddress).HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasMaxLength(25);
            builder.Property(p => p.UnqReferenceNumber).HasMaxLength(500);
            builder.Property(p => p.AppName).HasMaxLength(250);
            builder.Property(p => p.ClientMobileNumber).HasMaxLength(20);
            builder.Property(p => p.Result).HasMaxLength(250);
            #endregion
        }
    }
}
