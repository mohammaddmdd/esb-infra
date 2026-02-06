using BTM.Domain.IPGTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration.Ipg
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
            
            builder.Property(p => p.TransactionId).HasMaxLength(450);
            builder.Property(p => p.RequestId).HasMaxLength(500);
            builder.Property(p => p.Message).HasMaxLength(4000);
            builder.Property(p => p.CardNumber).HasMaxLength(250);            
            builder.Property(p => p.ClientIP).HasMaxLength(250);
            builder.Property(p => p.MaskedCardNumber).HasMaxLength(50);
            builder.Property(p => p.HashedCardNumber).HasMaxLength(500);
            builder.Property(p => p.EncryptCardNumber).HasMaxLength(500);           
            builder.Property(p => p.EndPointAddress).HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasMaxLength(25);
            builder.Property(p => p.UnqReferenceNumber).HasMaxLength(500);
            builder.Property(p => p.ShivaCode).HasMaxLength(250);
            builder.Property(p => p.ClientEmail).HasMaxLength(250);
            builder.Property(p => p.AppName).HasMaxLength(250);
            builder.Property(p => p.ClientMobileNumber).HasMaxLength(20);
            builder.Property(p => p.Result).HasMaxLength(250);
            builder.Property(p => p.DesDepositNumber).HasMaxLength(250);
            builder.Property(p => p.TransferFromDesc).HasMaxLength(250);
            builder.Property(p => p.TransferToDesc).HasMaxLength(250);
            builder.Property(p => p.DesDepositName).HasMaxLength(250);
            builder.Property(p => p.Pin2).HasMaxLength(20);
            builder.Property(p => p.Cvv2).HasMaxLength(20);
            builder.Property(p => p.ExpireMonth).HasMaxLength(20);
            builder.Property(p => p.ExpireYear).HasMaxLength(20);
            #endregion
        }
    }
}
