using BTM.Domain.PayaTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration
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

            builder.ToTable("PAYATRANSACTIONS");
            builder.Property(p => p.TransactionId).HasColumnType("VARCHAR2").HasMaxLength(450);
            builder.Property(p => p.TransferMoneyBillNumber).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.EndToEndId).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.CustomerNumber).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.DestinationIBAN).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.NationalCode).HasColumnType("VARCHAR2").HasMaxLength(20).IsUnicode();
            builder.Property(p => p.Amount).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.SourceDepositNumber).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.DepositIBAN).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.TransactionCode).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.SpecialNumber).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.FullName).HasColumnType("VARCHAR2").HasMaxLength(250).IsUnicode();
            builder.Property(p => p.AccountType).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.DestAccount).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.ErrorCode).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.Message).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.ShaparakTrackingNumber).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.ShaparakReferenceNumber).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.RequestId).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.Branch).HasColumnType("VARCHAR2").HasMaxLength(20).IsUnicode();
            builder.Property(p => p.EndPointAddress).HasColumnType("VARCHAR2").HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasColumnType("VARCHAR2").HasMaxLength(25);
            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.BaseDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.CreateDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.ActivationDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.Description).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.MetaData).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.Error).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.RegistrationDate).HasColumnType("TIMESTAMP").HasMaxLength(9);
            builder.Property(p => p.PayaType).HasColumnType("VARCHAR2").HasMaxLength(50);
            builder.Property(p => p.PersonnelCode).HasColumnType("VARCHAR2").HasMaxLength(50);
            builder.Property(p => p.UserName).HasColumnType("VARCHAR2").HasMaxLength(50);


            #endregion
        }
    }
}
