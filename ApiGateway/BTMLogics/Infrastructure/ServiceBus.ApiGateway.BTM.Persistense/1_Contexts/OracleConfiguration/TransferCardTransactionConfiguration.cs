using BTM.Domain.TransferCards;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration
{
    public class TransferCardTransactionConfiguration : IEntityTypeConfiguration<TransferCardTransaction>
    {
        public void Configure(EntityTypeBuilder<TransferCardTransaction> builder)
        {

            #region TransferCardTransaction

            builder
                .HasIndex(a => new { a.IsShaparak })
                .HasDatabaseName("IX_TransferCardTransaction_TransactionId");

            builder
                .HasIndex(a => new { a.AutoVerify })
                .HasDatabaseName("IX_TransferCardTransaction_AutoVerify");

            builder
                .HasIndex(a => new { a.IsShaparak })
                .HasDatabaseName("IX_TransferCardTransaction_IsShaparak");

            builder
                .HasIndex(a => new { a.RegistrationDate })
                .HasDatabaseName("IX_TransferCardTransaction_RegistrationDate");

            builder
                .HasIndex(a => new { a.TransactionType })
                .HasDatabaseName("IX_TransferCardTransaction_TransactionType");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasDatabaseName("IX_TransferCardTransaction_InsertDate");

            builder
                .HasIndex(a => new { a.ReferenceNumber })
                .HasDatabaseName("IX_TransferCardTransaction_ReferenceNumber");

            builder
                .HasIndex(a => new { a.ApprovalCode })
                .HasDatabaseName("IX_TransferCardTransaction_ApprovalCode");

            builder
                .HasIndex(a => new { a.SourceBin })
                .HasDatabaseName("IX_TransferCardTransaction_SourceBin");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasDatabaseName("IX_TransferCardTransaction_RequestId");

            builder
                .HasIndex(a => new { a.CardId })
                .HasDatabaseName("IX_TransferCardTransaction_CardId");

            builder.ToTable("TRANSFERCARDTRANSACTIONS");
            builder.Property(p => p.TransactionId).HasColumnType("VARCHAR2").HasMaxLength(450);
            builder.Property(p => p.Message).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.CardHolderName).HasColumnType("VARCHAR2").HasMaxLength(250).IsUnicode();
            builder.Property(p => p.EncryptSourcePAN).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.HashSourcePAN).HasColumnType("VARCHAR2").HasMaxLength(250).IsUnicode();
            builder.Property(p => p.MaskSourcePAN).HasColumnType("VARCHAR2").HasMaxLength(30).IsUnicode();
            builder.Property(p => p.EncryptDestinationPAN).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.HashDestinationPAN).HasColumnType("VARCHAR2").HasMaxLength(250).IsUnicode();
            builder.Property(p => p.MaskDestinationPAN).HasColumnType("VARCHAR2").HasMaxLength(30).IsUnicode();
            builder.Property(p => p.SecurityControl).HasColumnType("VARCHAR2").HasMaxLength(5).IsUnicode();
            builder.Property(p => p.SpecialNumber).HasColumnType("VARCHAR2").HasMaxLength(250).IsUnicode();
            builder.Property(p => p.ClientIp).HasColumnType("VARCHAR2").HasMaxLength(20).IsUnicode();
            builder.Property(p => p.MerchantId).HasColumnType("VARCHAR2").HasMaxLength(20).IsUnicode();
            builder.Property(p => p.TermId).HasColumnType("VARCHAR2").HasMaxLength(10).IsUnicode();
            builder.Property(p => p.TerminalType).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.ShaparakTID).HasColumnType("VARCHAR2").HasMaxLength(250).IsUnicode();
            builder.Property(p => p.ReferenceNumber).HasColumnType("VARCHAR2").HasMaxLength(250).IsUnicode();
            builder.Property(p => p.ApprovalCode).HasColumnType("VARCHAR2").HasMaxLength(250).IsUnicode();
            builder.Property(p => p.AdditionalResponseData).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.SecurityFactor).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.Error).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.SourceBin).HasColumnType("VARCHAR2").HasMaxLength(6).IsUnicode();
            builder.Property(p => p.RequestId).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.CardId).HasColumnType("VARCHAR2").HasMaxLength(30).IsUnicode();
            builder.Property(p => p.EndPointAddress).HasColumnType("VARCHAR2").HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasColumnType("VARCHAR2").HasMaxLength(25);
            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.BaseDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.CreateDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.TransactionDate).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.RegistrationDate).HasColumnType("TIMESTAMP").HasMaxLength(6);

            #endregion

        }
    }
}
