using BTM.Domain.PinChargePurchaseTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration
{
    public class PinChargePurchaseTransactionConfiguration : IEntityTypeConfiguration<PinChargePurchaseTransaction>
    {
        public void Configure(EntityTypeBuilder<PinChargePurchaseTransaction> builder)
        {

            #region PinChargePurchaseTransaction

            builder
                .HasIndex(a => new { a.TransactionId })
                .HasDatabaseName("IX_PinChargePurchaseTransaction_TransactionId");

            builder
                .HasIndex(a => new { a.TransactionType })
                .HasDatabaseName("IX_PinChargePurchaseTransaction_TransactionType");

            builder
                .HasIndex(a => new { a.IsSuccess })
                .HasDatabaseName("IX_PinChargePurchaseTransaction_IsSuccess");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasDatabaseName("IX_PinChargePurchaseTransaction_InsertDate");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasDatabaseName("IX_PinChargePurchaseTransaction_RequestId");

            builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasDatabaseName("IX_PinChargePurchaseTransaction_BaseDateTime");

            builder
                .HasIndex(a => new { a.UserTid })
                .HasDatabaseName("IX_PinChargePurchaseTransaction_UserTid");

            builder
                .HasIndex(a => new { a.ReferenceId })
                .HasDatabaseName("IX_PinChargePurchaseTransaction_ReferenceId");

            builder.ToTable("PINCHARGEPURCHASETRANSACTIONS");
            builder.Property(p => p.TransactionId).HasColumnType("VARCHAR2").HasMaxLength(450);
            builder.Property(p => p.ReferenceId).HasMaxLength(50).IsUnicode();
            builder.Property(p => p.NationalCode).HasColumnType("VARCHAR2").HasMaxLength(20).IsUnicode();
            builder.Property(p => p.Count).HasMaxLength(10).IsUnicode();
            builder.Property(p => p.ProductId).HasMaxLength(10).IsUnicode().IsUnicode();
            builder.Property(p => p.UserTid).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.MobileNumber).HasColumnType("VARCHAR2").HasMaxLength(20).IsUnicode();
            builder.Property(p => p.ErrorCode).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.EChargeId).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.Message).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.RequestId).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.EndPointAddress).HasColumnType("VARCHAR2").HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasColumnType("VARCHAR2").HasMaxLength(25);
            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.BaseDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.CreateDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();

            #endregion

        }
    }
}
