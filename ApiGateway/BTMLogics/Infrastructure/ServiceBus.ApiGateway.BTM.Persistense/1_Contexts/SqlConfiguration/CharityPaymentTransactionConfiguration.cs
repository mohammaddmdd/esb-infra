using BTM.Domain.CharityPaymentTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
{
    public class CharityPaymentTransactionConfiguration : IEntityTypeConfiguration<CharityPaymentTransaction>
    {
        public void Configure(EntityTypeBuilder<CharityPaymentTransaction> builder)
        {

            #region CharityPaymentTransaction

            builder
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_CharityPaymentTransactions_TransactionId");

            builder
                .HasIndex(a => new { a.TransactionType })
                .HasName("IX_CharityPaymentTransactions_TransactionType");

            builder
                .HasIndex(a => new { a.IsSuccess })
                .HasName("IX_CharityPaymentTransactions_IsSuccess");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_CharityPaymentTransactions_InsertDate");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_CharityPaymentTransactions_RequestId");

            builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasName("IX_CharityPaymentTransactions_BaseDateTime");

            builder.Property(p => p.TransactionId).HasMaxLength(450);
            builder.Property(p => p.Message).HasMaxLength(4000);
            builder.Property(p => p.RequestId).HasMaxLength(500);
            builder.Property(p => p.Amount).HasMaxLength(50);
            builder.Property(p => p.Guid).HasMaxLength(50);
            builder.Property(p => p.CompanyCode).HasMaxLength(10);
            builder.Property(p => p.ProductId).HasMaxLength(10);
            builder.Property(p => p.PAN).HasMaxLength(50);
            builder.Property(p => p.TraceNo).HasMaxLength(50);
            builder.Property(p => p.ReferenceNo).HasMaxLength(50);
            builder.Property(p => p.RequestDate).HasMaxLength(20);
            builder.Property(p => p.RequestTime).HasMaxLength(20);
            builder.Property(p => p.TerminalType).HasMaxLength(10);
            builder.Property(p => p.Sender).HasMaxLength(50);
            builder.Property(p => p.ReceivedDt).HasMaxLength(50);
            builder.Property(p => p.JwtToken).HasMaxLength(500);
            builder.Property(p => p.ErrorCode).HasMaxLength(30);
            builder.Property(p => p.EndPointAddress).HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasMaxLength(25);

            #endregion

        }
    }
}
