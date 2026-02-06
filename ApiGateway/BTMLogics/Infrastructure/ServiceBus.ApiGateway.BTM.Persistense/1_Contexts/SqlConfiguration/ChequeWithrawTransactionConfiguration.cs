using BTM.Domain.ChequeWithrawTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
{
    public class ChequeWithrawTransactionConfiguration : IEntityTypeConfiguration<ChequeWithrawTransaction>
    {
        public void Configure(EntityTypeBuilder<ChequeWithrawTransaction> builder)
        {

            #region ChequeWithrawTransaction

            builder
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_ChequeWithrawTransaction_TransactionId");

            builder
                .HasIndex(a => new { a.TransactionType })
                .HasName("IX_ChequeWithrawTransaction_TransactionType");

            builder
                .HasIndex(a => new { a.TransactionCode })
                .HasName("IX_ChequeWithrawTransaction_TransactionCode")
                .HasFilter("[TransactionCode] IS NOT NULL");

            builder
                .HasIndex(a => new { a.IsSuccess })
                .HasName("IX_ChequeWithrawTransaction_IsSuccess");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_ChequeWithrawTransaction_InsertDate");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_ChequeWithrawTransaction_RequestId");

            builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasName("IX_ChequeWithrawTransaction_BaseDateTime");

            builder.Property(p => p.TransactionId).HasMaxLength(450);
            builder.Property(p => p.Serial).HasMaxLength(500);
            builder.Property(p => p.Seri).HasMaxLength(500);
            builder.Property(p => p.SayadNumber).HasMaxLength(500);
            builder.Property(p => p.Date).HasMaxLength(30);
            builder.Property(p => p.CarrierName).HasMaxLength(250);
            builder.Property(p => p.CarrierLastName).HasMaxLength(250);
            builder.Property(p => p.CarrierPostalCode).HasMaxLength(30);
            builder.Property(p => p.CurrencySwiftCode).HasMaxLength(30);
            builder.Property(p => p.CarrierNationalCode).HasMaxLength(20);
            builder.Property(p => p.CreditorDepositNumber).HasMaxLength(50);
            builder.Property(p => p.CommittedDepositNumber).HasMaxLength(50);
            builder.Property(p => p.CarrierNationalityIsoCode).HasMaxLength(30);
            builder.Property(p => p.DocumentComment).HasMaxLength(4000);
            builder.Property(p => p.TypeOfCreditorCustomer).HasMaxLength(10);
            builder.Property(p => p.CreditorNationalCode).HasMaxLength(20);
            builder.Property(p => p.CreditorMobileNumber).HasMaxLength(20);
            builder.Property(p => p.CreditorPostalCode).HasMaxLength(30);
            builder.Property(p => p.CarrierAddress).HasMaxLength(500);
            builder.Property(p => p.CarrierMobileNumber).HasMaxLength(20);
            builder.Property(p => p.TransactionCode).HasMaxLength(500);
            builder.Property(p => p.ErrorCode).HasMaxLength(50);
            builder.Property(p => p.Message).HasMaxLength(4000);
            builder.Property(p => p.RequestId).HasMaxLength(500);
            builder.Property(p => p.EndPointAddress).HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasMaxLength(25);

            #endregion

        }
    }
}
