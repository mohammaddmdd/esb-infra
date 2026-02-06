using BTM.Domain.DirectChargingTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
{
    public class DirectChargingTransactionConfiguration : IEntityTypeConfiguration<DirectChargingTransaction>
    {
        public void Configure(EntityTypeBuilder<DirectChargingTransaction> builder)
        {

            #region DirectChargingTransaction

            builder
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_DirectChargingTransactions_TransactionId");

            builder
                .HasIndex(a => new { a.TransactionType })
                .HasName("IX_DirectChargingTransactions_TransactionType");

            builder
                .HasIndex(a => new { a.IsSuccess })
                .HasName("IX_DirectChargingTransactions_IsSuccess");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_DirectChargingTransactions_InsertDate");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_DirectChargingTransactions_RequestId");

            builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasName("IX_DirectChargingTransactions_BaseDateTime");

            builder.Property(p => p.TransactionId).HasMaxLength(450);
            builder.Property(p => p.Message).HasMaxLength(4000);
            builder.Property(p => p.RequestId).HasMaxLength(500);
            builder.Property(p => p.Guid).HasMaxLength(50);
            builder.Property(p => p.ProductId).HasMaxLength(10);
            builder.Property(p => p.PAN).HasMaxLength(50);
            builder.Property(p => p.MobileNumber).HasMaxLength(20);
            builder.Property(p => p.NationalCode).HasMaxLength(20);
            builder.Property(p => p.Desc).HasMaxLength(400);
            builder.Property(p => p.TraceNo).HasMaxLength(50);
            builder.Property(p => p.ReferenceNo).HasMaxLength(50);
            builder.Property(p => p.BranchIndex).HasMaxLength(20);
            builder.Property(p => p.RegionIndex).HasMaxLength(20);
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
