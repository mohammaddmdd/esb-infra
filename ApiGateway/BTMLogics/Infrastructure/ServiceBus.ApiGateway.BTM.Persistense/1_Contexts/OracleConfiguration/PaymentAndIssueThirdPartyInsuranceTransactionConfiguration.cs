using BTM.Domain.PaymentAndIssueThirdPartyInsuranceTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration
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

            builder.ToTable("PAYMENTANDISSUETHIRDPARTYINSURANCETRANSACTIONS");
            builder.Property(p => p.TransactionId).HasColumnType("VARCHAR2").HasMaxLength(450);
            builder.Property(p => p.Message).HasColumnType("NCLOB");
            builder.Property(p => p.RequestId).HasColumnType("VARCHAR2").HasMaxLength(500);
            builder.Property(p => p.PaymentId).HasColumnType("VARCHAR2").HasMaxLength(200);
            builder.Property(p => p.CardNumber).HasColumnType("VARCHAR2").HasMaxLength(50);
            builder.Property(p => p.BillIdentificationArg).HasColumnType("VARCHAR2").HasMaxLength(500);
            builder.Property(p => p.PaymentIdentificationArg).HasColumnType("VARCHAR2").HasMaxLength(500);
            builder.Property(p => p.Terminal).HasColumnType("VARCHAR2").HasMaxLength(100);
            builder.Property(p => p.TransDate).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.SeqNumber).HasColumnType("VARCHAR2").HasMaxLength(100);
            builder.Property(p => p.RefrenceNumber).HasColumnType("VARCHAR2").HasMaxLength(100);
            builder.Property(p => p.EndPointAddress).HasColumnType("VARCHAR2").HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasColumnType("VARCHAR2").HasMaxLength(25);
            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.BaseDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.CreateDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.TransDate).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.ErrorCode).HasColumnType("NCLOB");
            builder.Property(p => p.Amount).HasColumnType("NUMBER(18,2)");

            #endregion

        }
    }
}
