

using BTM.Domain.IPGTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration.Ipg
{
    public class IPGGetAccountInformationDetailConfiguration : IEntityTypeConfiguration<IPGGetAccountInformationDetail>
    {
        #region IPGGetAccountInformationDetail
                
        public void Configure(EntityTypeBuilder<IPGGetAccountInformationDetail> builder)
        {
            #region IPGGetAccountInformation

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
             .HasDatabaseName("IX_IPGGetAccountInformation_EncryptDestinationPAN");

            builder
            .HasIndex(a => new { a.HashedCardNumber })
            .HasDatabaseName("IX_IPGGetAccountInformation_HashDestinationPAN");

            builder
            .HasIndex(a => new { a.ShivaCode })
            .HasDatabaseName("IX_IPGGetAccountInformation_ShivaCode");

            builder
            .HasIndex(a => new { a.DestinationAccountNumber })
            .HasDatabaseName("IX_IPGGetAccountInformation_DestinationAccountNumber");

            builder
               .HasIndex(a => new { a.ReferenceNumber, a.TransactionDate, a.TransactionType })
               .HasDatabaseName("IX_IPGGetAccountInformation_RefDateType");

            builder.Property(p => p.TransactionId).HasMaxLength(450);
            builder.Property(p => p.RequestId).HasMaxLength(500);
            builder.Property(p => p.Message).HasMaxLength(4000);
            builder.Property(p => p.CardNumber).HasMaxLength(250);
            builder.Property(p => p.ShivaCode).HasMaxLength(250);
            builder.Property(p => p.ClientEmail).HasMaxLength(250);
            builder.Property(p => p.ClientIP).HasMaxLength(250);
            builder.Property(p => p.MaskedCardNumber).HasMaxLength(50);
            builder.Property(p => p.HashedCardNumber).HasMaxLength(500);
            builder.Property(p => p.EncryptCardNumber).HasMaxLength(500);
            builder.Property(p => p.EndPointAddress).HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasMaxLength(25);
            builder.Property(p => p.UnqReferenceNumber).HasMaxLength(500);
            builder.Property(p => p.AppName).HasMaxLength(250);
            builder.Property(p => p.DestinationAccountNumber).HasMaxLength(250);
            builder.Property(p => p.ClientMobileNumber).HasMaxLength(20);
            builder.Property(p => p.Result).HasMaxLength(250);
            #endregion

        }

        #endregion
    }
}
