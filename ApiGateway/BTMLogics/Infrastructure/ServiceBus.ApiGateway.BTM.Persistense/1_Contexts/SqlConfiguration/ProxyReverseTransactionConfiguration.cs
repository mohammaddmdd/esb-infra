using BTM.Domain.ProxyReverseTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
{
    public class ProxyReverseTransactionConfiguration : IEntityTypeConfiguration<ProxyReverseTransaction>
    {
        public void Configure(EntityTypeBuilder<ProxyReverseTransaction> builder)
        {
            #region ProxyReverseTransaction

            builder
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_ProxyReverseTransaction_TransactionId");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_ProxyReverseTransaction_InsertDate");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_ProxyReverseTransaction_RequestId");

            builder.Property(p => p.TransactionId).HasMaxLength(450);
            builder.Property(p => p.RequestUrl).HasMaxLength(500);
            builder.Property(p => p.RequestZone).HasColumnType("nvarchar(25)");
            builder.Property(p => p.RequestId).HasMaxLength(500);

            #endregion

        }
    }
}
