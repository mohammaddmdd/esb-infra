using BTM.Domain.BcpTopupTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
{
    public class BcpTopupTransactionConfiguration : IEntityTypeConfiguration<BcpTopupTransaction>
    {
        public void Configure(EntityTypeBuilder<BcpTopupTransaction> builder)
        {

            #region BcpTopupTransaction

            builder
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_BcpTopupTransactions_TransactionId");

            builder
                .HasIndex(a => new { a.TransactionType })
                .HasName("IX_BcpTopupTransactions_TransactionType");

            builder
                .HasIndex(a => new { a.IsSuccess })
                .HasName("IX_BcpTopupTransactions_IsSuccess");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_BcpTopupTransactions_InsertDate");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_BcpTopupTransactions_RequestId");

            builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasName("IX_BcpTopupTransactions_BaseDateTime");

            builder.Property(p => p.TransactionId).HasMaxLength(450);
            builder.Property(p => p.Message).HasMaxLength(4000);
            builder.Property(p => p.RequestId).HasMaxLength(500);
            builder.Property(p => p.Guid).HasMaxLength(50);
            builder.Property(p => p.Sender).HasMaxLength(50);
            builder.Property(p => p.JwtToken).HasMaxLength(500);
            builder.Property(p => p.ProductId).HasMaxLength(10);
            builder.Property(p => p.PAN).HasMaxLength(50);
            builder.Property(p => p.MobileNumber).HasMaxLength(20);
            builder.Property(p => p.ChargeMobileNumber).HasMaxLength(20);
            builder.Property(p => p.TraceNo).HasMaxLength(50);
            builder.Property(p => p.ReferenceNo).HasMaxLength(50);
            builder.Property(p => p.RequestDate).HasMaxLength(20);
            builder.Property(p => p.RequestTime).HasMaxLength(20);
            builder.Property(p => p.TerminalType).HasMaxLength(10);
            builder.Property(p => p.TerminalCode).HasMaxLength(10);
            builder.Property(p => p.ReceivedDt).HasMaxLength(50);
            builder.Property(p => p.ErrorCode).HasMaxLength(30);
            builder.Property(p => p.Amount).HasMaxLength(50);
            builder.Property(p => p.ChargeType).HasMaxLength(10);
            builder.Property(p => p.TopupType).HasMaxLength(10);
            builder.Property(p => p.OperatorId).HasMaxLength(10);
            builder.Property(p => p.EndPointAddress).HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasMaxLength(25);

            #endregion

        }
    }
}
