using BTM.Domain.TransferCards;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
{
    public class TransferCardTransactionConfiguration : IEntityTypeConfiguration<TransferCardTransaction>
    {
        public void Configure(EntityTypeBuilder<TransferCardTransaction> builder)
        {

            #region TransferCardTransaction

            builder
                .HasIndex(a => new { a.IsShaparak })
                .HasName("IX_TransferCardTransaction_TransactionId");

            builder
                .HasIndex(a => new { a.AutoVerify })
                .HasName("IX_TransferCardTransaction_AutoVerify");

            builder
                .HasIndex(a => new { a.IsShaparak })
                .HasName("IX_TransferCardTransaction_IsShaparak");

            builder
                .HasIndex(a => new { a.RegistrationDate })
                .HasName("IX_TransferCardTransaction_RegistrationDate");

            builder
                .HasIndex(a => new { a.TransactionType })
                .HasName("IX_TransferCardTransaction_TransactionType");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_TransferCardTransaction_InsertDate");

            builder
                .HasIndex(a => new { a.ReferenceNumber })
                .HasName("IX_TransferCardTransaction_ReferenceNumber");

            builder
                .HasIndex(a => new { a.ApprovalCode })
                .HasName("IX_TransferCardTransaction_ApprovalCode");

            builder
                .HasIndex(a => new { a.SourceBin })
                .HasName("IX_TransferCardTransaction_SourceBin");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_TransferCardTransaction_RequestId");

            builder
                .HasIndex(a => new { a.CardId })
                .HasName("IX_TransferCardTransaction_CardId");

            builder.Property(p => p.TransactionId).HasMaxLength(450);
            builder.Property(p => p.Message).HasMaxLength(4000);
            builder.Property(p => p.CardHolderName).HasMaxLength(250);
            builder.Property(p => p.EncryptSourcePAN).HasMaxLength(500);
            builder.Property(p => p.HashSourcePAN).HasMaxLength(250);
            builder.Property(p => p.MaskSourcePAN).HasMaxLength(30);
            builder.Property(p => p.EncryptDestinationPAN).HasMaxLength(500);
            builder.Property(p => p.HashDestinationPAN).HasMaxLength(250);
            builder.Property(p => p.MaskDestinationPAN).HasMaxLength(30);
            builder.Property(p => p.SecurityControl).HasMaxLength(5);
            builder.Property(p => p.SpecialNumber).HasMaxLength(250);
            builder.Property(p => p.ClientIp).HasMaxLength(20);
            builder.Property(p => p.MerchantId).HasMaxLength(20);
            builder.Property(p => p.TermId).HasMaxLength(10);
            builder.Property(p => p.TerminalType).HasMaxLength(50);
            builder.Property(p => p.ShaparakTID).HasMaxLength(250);
            builder.Property(p => p.ReferenceNumber).HasMaxLength(250);
            builder.Property(p => p.ApprovalCode).HasMaxLength(250);
            builder.Property(p => p.AdditionalResponseData).HasMaxLength(4000);
            builder.Property(p => p.SecurityFactor).HasMaxLength(4000);
            builder.Property(p => p.Error).HasMaxLength(4000);
            builder.Property(p => p.SourceBin).HasMaxLength(6);
            builder.Property(p => p.RequestId).HasMaxLength(500);
            builder.Property(p => p.CardId).HasMaxLength(30);
            builder.Property(p => p.EndPointAddress).HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasMaxLength(25);

            #endregion

        }
    }
}
