using BTM.Domain.IPGTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration.Ipg
{
    public class IPGTransactionConfiguration : IEntityTypeConfiguration<IPGTransaction>
    {
        public void Configure(EntityTypeBuilder<IPGTransaction> builder)
        {
            #region IPGTransaction

            builder
                .HasIndex(a => new { a.TransactionId })
                .HasDatabaseName("IX_IPGTransaction_TransactionId");

            builder
                .HasIndex(a => new { a.IsSuccess })
                .HasDatabaseName("IX_IPGTransaction_IsSuccess");

            builder
                .HasIndex(a => new { a.CreateDateTime })
                .HasDatabaseName("IX_IPGTransaction_CreateDateTime");          

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasDatabaseName("IX_IPGTransaction_InsertDate");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasDatabaseName("IX_IPGTransaction_RequestId");

            builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasDatabaseName("IX_IPGTransaction_BaseDateTime");

            builder
                .HasIndex(a => new { a.TransactionType })
                .HasDatabaseName("IX_IPGTransaction_TransactionType");

            builder
                .HasIndex(a => new { a.RsCode })
                .HasDatabaseName("IX_IPGTransaction_RsCode");

            builder
                .HasIndex(a => new { a.ReferenceNumber })
                .HasDatabaseName("IX_IPGTransaction_ReferenceNumber");

            builder
             .HasIndex(a => new { a.TermId })
             .HasDatabaseName("IX_IPGTransaction_TermId");

            builder
            .HasIndex(a => new { a.MTerminalType })
            .HasDatabaseName("IX_IPGTransaction_MTerminalType");

            builder
           .HasIndex(a => new { a.MerchantCode })
           .HasDatabaseName("IX_IPGTransaction_MerchantCode");

            builder
             .HasIndex(a => new { a.UnqReferenceNumber })
             .HasDatabaseName("IX_IPGTransaction_UnqReferenceNumber");         

            builder
             .HasIndex(a => new { a.EncryptCardNumber })
             .HasDatabaseName("IX_IPGTransaction_EncryptCardNumber");

            builder
            .HasIndex(a => new { a.HashedCardNumber })
            .HasDatabaseName("IX_IPGTransaction_HashedCardNumber");

            builder
               .HasIndex(a => new { a.ReferenceNumber, a.TransactionDate, a.TransactionType })
               .HasDatabaseName("IX_IPGTransaction_RefDateType");

            builder.Property(p => p.TransactionId).HasMaxLength(450);
            builder.Property(p => p.Message).HasMaxLength(4000);
            builder.Property(p => p.RequestId).HasMaxLength(500);
            builder.Property(p => p.EndPointAddress).HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasMaxLength(25);
            builder.Property(p => p.UnqReferenceNumber).HasMaxLength(500);
            builder.Property(p => p.MaskedCardNumber).HasMaxLength(50);
            builder.Property(p => p.HashedCardNumber).HasMaxLength(500);
            builder.Property(p => p.EncryptCardNumber).HasMaxLength(500);

            #endregion
        }
    }
}
