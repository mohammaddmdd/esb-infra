using BTM.Domain.PayaTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
{
    public class PayaTransactionConfiguration : IEntityTypeConfiguration<PayaTransaction>
    {
        public void Configure(EntityTypeBuilder<PayaTransaction> builder)
        {

            #region PayaTransaction

            builder
                .HasIndex(a => new { a.TransactionId })
                .HasDatabaseName("IX_PayaTransaction_TransactionId");

            builder
                .HasIndex(a => new { a.TransactionType })
                .HasDatabaseName("IX_PayaTransaction_TransactionType");

            builder
                .HasIndex(a => new { a.IsSuccess })
                .HasDatabaseName("IX_PayaTransaction_IsSuccess");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasDatabaseName("IX_PayaTransaction_InsertDate");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasDatabaseName("IX_PayaTransaction_RequestId");

            builder
                .HasIndex(a => new { a.ActivationDateTime })
                .HasDatabaseName("IX_PayaTransaction_ActivationDateTime")
                .HasFilter("[ActivationDateTime] IS NOT NULL");

            builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasDatabaseName("IX_PayaTransaction_BaseDateTime");

            builder.Property(p => p.TransactionId).HasMaxLength(450);
            builder.Property(p => p.TransferMoneyBillNumber).HasMaxLength(500);
            builder.Property(p => p.EndToEndId).HasMaxLength(500);
            builder.Property(p => p.CustomerNumber).HasMaxLength(50);
            builder.Property(p => p.DestinationIBAN).HasMaxLength(50);
            builder.Property(p => p.NationalCode).HasMaxLength(20);
            builder.Property(p => p.Amount).HasMaxLength(50);
            builder.Property(p => p.SourceDepositNumber).HasMaxLength(50);
            builder.Property(p => p.DepositIBAN).HasMaxLength(50);
            builder.Property(p => p.TransactionCode).HasMaxLength(500);
            builder.Property(p => p.SpecialNumber).HasMaxLength(500);
            builder.Property(p => p.FullName).HasMaxLength(250);
            builder.Property(p => p.AccountType).HasMaxLength(50);
            builder.Property(p => p.DestAccount).HasMaxLength(50);
            builder.Property(p => p.ErrorCode).HasMaxLength(50);
            builder.Property(p => p.Message).HasMaxLength(4000);
            builder.Property(p => p.ShaparakTrackingNumber).HasMaxLength(500);
            builder.Property(p => p.ShaparakReferenceNumber).HasMaxLength(500);
            builder.Property(p => p.RequestId).HasMaxLength(500);
            builder.Property(p => p.Branch).HasMaxLength(20);
            builder.Property(p => p.EndPointAddress).HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasMaxLength(25);
            builder.Property(p => p.RegistrationDate).HasColumnType("DateTime2(3)");
            builder.Property(p => p.PayaType).HasMaxLength(50);
            builder.Property(p => p.PersonnelCode).HasMaxLength(50);
            builder.Property(p => p.UserName).HasMaxLength(50);
            #endregion


        }
    }
}
