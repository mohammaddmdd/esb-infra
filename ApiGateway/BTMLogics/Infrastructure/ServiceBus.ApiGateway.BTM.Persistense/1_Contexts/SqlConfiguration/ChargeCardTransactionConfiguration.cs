using BTM.Domain.ChargeCardTransaction;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
{
    public class ChargeCardTransactionConfiguration : IEntityTypeConfiguration<ChargeCardTransaction>
    {
        public void Configure(EntityTypeBuilder<ChargeCardTransaction> builder)
        {

            #region ChargeCardTransaction

            builder
               .HasIndex(a => new { a.TransactionId })
               .HasName("IX_ChargeCardTransaction_TransactionId");

            builder
               .HasIndex(a => new { a.IsSuccess })
               .HasName("IX_ChargeCardTransaction_IsSuccess");

            builder
               .HasIndex(a => new { a.CreateDateTime })
               .HasName("IX_ChargeCardTransaction_CreateDateTime");

            builder
               .HasIndex(a => new { a.InsertDate })
               .HasName("IX_ChargeCardTransaction_InsertDate");

            builder
               .HasIndex(a => new { a.RequestId })
               .HasName("IX_ChargeCardTransaction_RequestId");

            builder
               .HasIndex(a => new { a.BaseDateTime })
               .HasName("IX_ChargeCardTransaction_BaseDateTime");

            builder
               .HasIndex(a => new { a.TransDate })
               .HasName("IX_ChargeCardTransaction_TransDate");

            builder
               .HasIndex(a => new { a.SeqNumber })
               .HasName("IX_ChargeCardTransaction_SeqNumber");

            builder
               .HasIndex(a => new { a.ReferenceNumber })
               .HasName("IX_ChargeCardTransaction_ReferenceNumber");

            builder
               .HasIndex(a => new { a.TransactionType })
               .HasName("IX_ChargeCardTransaction_TransactionType");

            builder
               .HasIndex(a => new { a.RsCode })
               .HasName("IX_ChargeCardTransaction_RsCode");

            builder
               .HasIndex(a => new { a.TransactionDate })
               .HasName("IX_ChargeCardTransaction_TransactionDate");

            builder.Property(p => p.TransactionId).HasMaxLength(450);
            builder.Property(p => p.Message).HasMaxLength(4000);
            builder.Property(p => p.RequestId).HasMaxLength(500);
            builder.Property(p => p.HashCardNumber).HasMaxLength(4000);
            builder.Property(p => p.EncryptCardNumber).HasMaxLength(4000);
            builder.Property(p => p.MaskCardNumber).HasMaxLength(30);
            builder.Property(p => p.Email).HasMaxLength(400);
            builder.Property(p => p.ClientIP).HasMaxLength(50);
            builder.Property(p => p.SeqCounter).HasMaxLength(50);
            builder.Property(p => p.Terminal).HasMaxLength(100);
            builder.Property(p => p.Mobile).HasMaxLength(20);
            builder.Property(p => p.SeqNumber).HasMaxLength(100);
            builder.Property(p => p.ReferenceNumber).HasMaxLength(100);
            builder.Property(p => p.CardPin).HasMaxLength(50);
            builder.Property(p => p.CardSerial).HasMaxLength(50);
            builder.Property(p => p.EndPointAddress).HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasMaxLength(25);

            #endregion

        }
    }
}
