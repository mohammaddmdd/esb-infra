using BTM.Domain.ChargeCardTransaction;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration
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

            builder.ToTable("CHARGECARDTRANSACTIONS");
            builder.Property(p => p.TransactionId).HasColumnType("VARCHAR2").HasMaxLength(450);
            builder.Property(p => p.Message).HasColumnType("NCLOB");
            builder.Property(p => p.RequestId).HasColumnType("VARCHAR2").HasMaxLength(500);
            builder.Property(p => p.HashCardNumber).HasColumnType("NCLOB");
            builder.Property(p => p.EncryptCardNumber).HasColumnType("NCLOB");
            builder.Property(p => p.MaskCardNumber).HasColumnType("VARCHAR2").HasMaxLength(30);
            builder.Property(p => p.Email).HasColumnType("VARCHAR2").HasMaxLength(400);
            builder.Property(p => p.ClientIP).HasColumnType("VARCHAR2").HasMaxLength(50);
            builder.Property(p => p.SeqCounter).HasColumnType("VARCHAR2").HasMaxLength(50);
            builder.Property(p => p.Terminal).HasColumnType("VARCHAR2").HasMaxLength(100);
            builder.Property(p => p.Mobile).HasColumnType("VARCHAR2").HasMaxLength(20);
            builder.Property(p => p.SeqNumber).HasColumnType("VARCHAR2").HasMaxLength(100);
            builder.Property(p => p.ReferenceNumber).HasColumnType("VARCHAR2").HasMaxLength(100);
            builder.Property(p => p.CardPin).HasColumnType("VARCHAR2").HasMaxLength(50);
            builder.Property(p => p.CardSerial).HasColumnType("VARCHAR2").HasMaxLength(50);
            builder.Property(p => p.EndPointAddress).HasColumnType("VARCHAR2").HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasColumnType("VARCHAR2").HasMaxLength(25);
            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.BaseDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.CreateDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.ErrorCode).HasColumnType("NCLOB");
            builder.Property(p => p.TransDate).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.TransactionDate).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.CardRealAmount).HasColumnType("NUMBER(18,2)");
            builder.Property(p => p.CardAmount).HasColumnType("NUMBER(18,2)");


            #endregion

        }
    }
}
