using BTM.Domain.GroupPaymentTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
{
    public class GroupPaymentTransactionConfiguration : IEntityTypeConfiguration<GroupPaymentTransaction>
    {
        public void Configure(EntityTypeBuilder<GroupPaymentTransaction> builder)
        {

            #region GroupPaymentTransaction

            builder
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_GroupPaymentTransactions_TransactionId");

            builder
                .HasIndex(a => new { a.TransactionType })
                .HasName("IX_GroupPaymentTransactions_TransactionType");

            builder
                .HasIndex(a => new { a.IsSuccess })
                .HasName("IX_GroupPaymentTransactions_IsSuccess");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_GroupPaymentTransactions_InsertDate");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_GroupPaymentTransactions_RequestId");

            builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasName("IX_GroupPaymentTransactions_BaseDateTime");

            builder.Property(p => p.TransactionId).HasMaxLength(450);
            builder.Property(p => p.Message).HasMaxLength(4000);
            builder.Property(p => p.RequestId).HasMaxLength(500);
            builder.Property(p => p.CustomerNumber).HasMaxLength(100);
            builder.Property(p => p.SourceDeposit).HasMaxLength(200);
            builder.Property(p => p.RefundDeposit).HasMaxLength(200);
            builder.Property(p => p.DiscountPercent).HasMaxLength(50);
            builder.Property(p => p.SourceDepositCommission).HasMaxLength(50);
            builder.Property(p => p.SourceFilePath).HasMaxLength(800);
            builder.Property(p => p.DestinationFilePath).HasMaxLength(800);
            builder.Property(p => p.EndPointAddress).HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasMaxLength(25);
            builder.Property(p => p.Checksum).HasMaxLength(500);
            builder.Property(p => p.FileName).HasMaxLength(500);
            builder.Property(p => p.Billnumber).HasMaxLength(255);
            builder.Property(p => p.Description).HasMaxLength(255);

            #endregion

        }
    }
}
