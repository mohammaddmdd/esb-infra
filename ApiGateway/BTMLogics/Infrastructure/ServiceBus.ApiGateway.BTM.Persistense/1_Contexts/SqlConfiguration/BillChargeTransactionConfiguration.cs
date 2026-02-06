using BTM.Domain.BillChargeTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
{
    public class BillChargeTransactionConfiguration : IEntityTypeConfiguration<BillChargeTransaction>
    {
        public void Configure(EntityTypeBuilder<BillChargeTransaction> builder)
        {
            #region BillChargeTransaction

            builder
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_BillChargeTransaction_TransactionId");

            builder
              .HasIndex(a => new { a.TransactionType })
              .HasName("IX_BillChargeTransaction_TransactionType");

            builder
              .HasIndex(a => new { a.Guid })
              .HasName("IX_BillChargeTransaction_Guid")
              .HasFilter("[Guid] IS NOT NULL");

            builder
                .HasIndex(a => new { a.PaymentId })
                .HasName("IX_BillChargeTransaction_PaymentId")
                .HasFilter("[PaymentId] IS NOT NULL");

            builder
                .HasIndex(a => new { a.BillId })
                .HasName("IX_BillChargeTransaction_BillId")
                .HasFilter("[BillId] IS NOT NULL");

            builder
                .HasIndex(a => new { a.TraceNo })
                .HasName("IX_BillChargeTransaction_TraceNo")
                .HasFilter("[TraceNo] IS NOT NULL");

            builder
                .HasIndex(a => new { a.ReferenceNo })
                .HasName("IX_BillChargeTransaction_ReferenceNo")
                .HasFilter("[ReferenceNo] IS NOT NULL");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_BillChargeTransaction_InsertDate");

            builder
                .HasIndex(a => new { a.IsSuccess })
                .HasName("IX_BillChargeTransaction_IsSuccess");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_BillChargeTransaction_RequestId");

            builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasName("IX_BillChargeTransaction_BaseDateTime");

            builder.Property(p => p.TransactionId).HasMaxLength(450);
            builder.Property(p => p.Guid).HasMaxLength(250);
            builder.Property(p => p.RequestDate).HasMaxLength(20);
            builder.Property(p => p.RequestTime).HasMaxLength(20);
            builder.Property(p => p.BranchIndex).HasMaxLength(50);
            builder.Property(p => p.RegionIndex).HasMaxLength(50);
            builder.Property(p => p.Amount).HasMaxLength(50);
            builder.Property(p => p.BillId).HasMaxLength(250);
            builder.Property(p => p.PaymentId).HasMaxLength(250);
            builder.Property(p => p.Period).HasMaxLength(20);
            builder.Property(p => p.OrganizationType).HasMaxLength(50);
            builder.Property(p => p.FileNumber).HasMaxLength(250);
            builder.Property(p => p.CompanyCode).HasMaxLength(50);
            builder.Property(p => p.PAN).HasMaxLength(30);
            builder.Property(p => p.ReferenceNo).HasMaxLength(250);
            builder.Property(p => p.TraceNo).HasMaxLength(250);
            builder.Property(p => p.TerminalType).HasMaxLength(50);
            builder.Property(p => p.ReceivedDt).HasMaxLength(30);
            builder.Property(p => p.jwtToken).HasMaxLength(500);
            builder.Property(p => p.ErrorCode).HasMaxLength(50);
            builder.Property(p => p.Message).HasMaxLength(4000);
            builder.Property(p => p.RequestId).HasMaxLength(500);
            builder.Property(p => p.TerminalId).HasMaxLength(50);
            builder.Property(p => p.EndPointAddress).HasMaxLength(250);
            builder.Property(p => p.Rial).HasMaxLength(50);
            builder.Property(p => p.DestinationZone).HasMaxLength(25);

            #endregion

        }
    }
}
