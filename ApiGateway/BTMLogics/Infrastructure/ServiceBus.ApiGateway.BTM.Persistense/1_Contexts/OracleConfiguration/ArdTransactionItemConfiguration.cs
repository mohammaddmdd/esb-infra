using BTM.Domain.ArdPayments.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration
{
    public class ArdTransactionItemConfiguration : IEntityTypeConfiguration<ArdTransactionItem>
    {
        public void Configure(EntityTypeBuilder<ArdTransactionItem> builder)
        {
            #region ArdTransactionItem

            builder.ToTable("ARDTRANSACTIONITEMS");
            builder.Property(p => p.DestinationAccountNumber).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.DestinationComment).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.EscrowComment).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.EscrowAccountNumber).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.PaymentId).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.BaseDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);

            #endregion
        }
    }
}
