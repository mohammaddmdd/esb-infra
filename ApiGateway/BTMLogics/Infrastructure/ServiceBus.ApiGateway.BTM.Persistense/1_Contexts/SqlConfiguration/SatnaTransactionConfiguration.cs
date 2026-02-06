using BTM.Domain.SatnaTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
{
    public class SatnaTransactionConfiguration : IEntityTypeConfiguration<SatnaTransaction>
    {
        public void Configure(EntityTypeBuilder<SatnaTransaction> builder)
        {
            #region SatnaTransaction

            builder
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_SatnaTransaction_TransactionId");

            builder
                .HasIndex(a => new { a.TransactionType })
                .HasName("IX_SatnaTransaction_TransactionType");

            builder
                .HasIndex(a => new { a.IsSuccess })
                .HasName("IX_SatnaTransaction_IsSuccess");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_SatnaTransaction_InsertDate");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_SatnaTransaction_RequestId");

            builder
                .HasIndex(a => new { a.ActivationDateTime })
                .HasName("IX_SatnaTransaction_ActivationDateTime")
                .HasFilter("[ActivationDateTime] IS NOT NULL");

            builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasName("IX_SatnaTransaction_BaseDateTime");

            builder.Property(p => p.TransactionId).HasMaxLength(450);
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
            builder.Property(p => p.Date).HasMaxLength(30);
            builder.Property(p => p.UserReferenceNumber).HasMaxLength(500);
            builder.Property(p => p.ErrorCode).HasMaxLength(50);
            builder.Property(p => p.Message).HasMaxLength(4000);
            builder.Property(p => p.RequestId).HasMaxLength(500);
            builder.Property(p => p.Branch).HasMaxLength(20);
            builder.Property(p => p.EndPointAddress).HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasMaxLength(25);
            builder.Property(p => p.ShaparakTrackingNumber).HasMaxLength(500);
            builder.Property(p => p.ShaparakReferenceNumber).HasMaxLength(500);
            builder.Property(p => p.Description).HasMaxLength(500);
            builder.Property(p => p.Error).HasMaxLength(500);
            builder.Property(p => p.RegistrationDate).HasColumnType("DateTime2(3)");

            #endregion
        }
    }
}