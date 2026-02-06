using BTM.Domain.PaymentAndIssueThirdPartyInsuranceTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
{
    public class PaymentAndIssueThirdPartyInsuranceTransactionConfiguration : IEntityTypeConfiguration<PaymentAndIssueThirdPartyInsuranceTransaction>
    {
        public void Configure(EntityTypeBuilder<PaymentAndIssueThirdPartyInsuranceTransaction> builder)
        {

            #region PaymentAndIssueThirdPartyInsuranceTransaction

            builder
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_PaymentAndIssueThirdPartyInsuranceTransactions_TransactionId");

            builder
                .HasIndex(a => new { a.TransactionType })
                .HasName("IX_PaymentAndIssueThirdPartyInsuranceTransactions_TransactionType");

            builder
                .HasIndex(a => new { a.IsSuccess })
                .HasName("IX_PaymentAndIssueThirdPartyInsuranceTransactions_IsSuccess");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_PaymentAndIssueThirdPartyInsuranceTransactions_InsertDate");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_PaymentAndIssueThirdPartyInsuranceTransactions_RequestId");

            builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasName("IX_PaymentAndIssueThirdPartyInsuranceTransactions_BaseDateTime");

            builder.Property(p => p.TransactionId).HasMaxLength(450);
            builder.Property(p => p.Message).HasMaxLength(4000);
            builder.Property(p => p.RequestId).HasMaxLength(500);
            builder.Property(p => p.Amount).HasMaxLength(50);
            builder.Property(p => p.PaymentId).HasMaxLength(200);
            builder.Property(p => p.CardNumber).HasMaxLength(50);
            builder.Property(p => p.BillIdentificationArg).HasMaxLength(500);
            builder.Property(p => p.PaymentIdentificationArg).HasMaxLength(500);
            builder.Property(p => p.Terminal).HasMaxLength(100);
            builder.Property(p => p.TransDate).HasMaxLength(20);
            builder.Property(p => p.SeqNumber).HasMaxLength(100);
            builder.Property(p => p.RefrenceNumber).HasMaxLength(100);
            builder.Property(p => p.EndPointAddress).HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasMaxLength(25);

            #endregion

        }
    }
}
