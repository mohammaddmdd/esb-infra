using BTM.Domain.ChargingTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
{
    public class ChargingTransactionConfiguration : IEntityTypeConfiguration<ChargingTransaction>
    {
        public void Configure(EntityTypeBuilder<ChargingTransaction> builder)
        {
            #region ChargingTransaction

           builder
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_ChargingTransaction_TransactionId");

           builder
                .HasIndex(a => new { a.TransactionType })
                .HasName("IX_ChargingTransaction_TransactionType");

           builder
                .HasIndex(a => new { a.Guid })
                .HasName("IX_ChargingTransaction_Guid")
                .HasFilter("[Guid] IS NOT NULL");

           builder
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_ChargingTransaction_InsertDate");

           builder
                .HasIndex(a => new { a.ProductItems })
                .HasName("IX_ChargingTransaction_ProductItems")
                .HasFilter("[ProductItems] IS NOT NULL");

           builder
                .HasIndex(a => new { a.TraceNo })
                .HasName("IX_ChargingTransaction_TraceNo")
                .HasFilter("[TraceNo] IS NOT NULL");

           builder
                .HasIndex(a => new { a.ReferenceNo })
                .HasName("IX_ChargingTransaction_ReferenceNo")
                .HasFilter("[ReferenceNo] IS NOT NULL");

           builder
                .HasIndex(a => new { a.IsSuccess })
                .HasName("IX_ChargingTransaction_IsSuccess");

           builder
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_ChargingTransaction_RequestId");

           builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasName("IX_ChargingTransaction_BaseDateTime");

           builder.Property(p => p.TransactionId).HasMaxLength(450);
           builder.Property(p => p.SerialNum).HasMaxLength(500);
           builder.Property(p => p.Pin).HasMaxLength(500);
           builder.Property(p => p.TraceNo).HasMaxLength(250);
           builder.Property(p => p.ReferenceNo).HasMaxLength(250);
           builder.Property(p => p.ReceivedDt).HasMaxLength(30);
           builder.Property(p => p.Guid).HasMaxLength(250);
           builder.Property(p => p.ProductItems).HasMaxLength(250);
           builder.Property(p => p.CompanyCode).HasMaxLength(50);
           builder.Property(p => p.PAN).HasMaxLength(30);
           builder.Property(p => p.RequestDate).HasMaxLength(20);
           builder.Property(p => p.RequestTime).HasMaxLength(20);
           builder.Property(p => p.BranchIndex).HasMaxLength(50);
           builder.Property(p => p.RegionIndex).HasMaxLength(50);
           builder.Property(p => p.TerminalType).HasMaxLength(50);
           builder.Property(p => p.jwtToken).HasMaxLength(500);
           builder.Property(p => p.ErrorCode).HasMaxLength(50);
           builder.Property(p => p.Message).HasMaxLength(4000);
           builder.Property(p => p.RequestId).HasMaxLength(500);
           builder.Property(p => p.TerminalId).HasMaxLength(50);
           builder.Property(p => p.EndPointAddress).HasMaxLength(250);
           builder.Property(p => p.DestinationZone).HasMaxLength(25);

         #endregion

        }
    }
}
