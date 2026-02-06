using BTM.Domain.PinChargePurchaseTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration
{
    public class PinChargeVoucherConfiguration : IEntityTypeConfiguration<PinChargeVoucher>
    {
        public void Configure(EntityTypeBuilder<PinChargeVoucher> builder)
        {

            #region PinChargeVoucher

            builder
                .HasKey(e => e.Id)
                .HasName("PK_PinChargeVoucher");

            builder
              .HasOne(v => v.PinChargePurchaseTransaction)
              .WithMany(p => p.PinChargeVouchers);

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasDatabaseName("IX_PinChargeVoucher_InsertDate");

            builder
               .HasIndex(a => new { a.BaseDateTime })
               .HasDatabaseName("IX_PinChargeVoucher_BaseDateTime");

            builder.ToTable("PINCHARGEVOUCHERS");
            builder.Property(p => p.Pin).HasColumnType("VARCHAR2").HasMaxLength(2000).IsUnicode();
            builder.Property(p => p.Serial).HasColumnType("VARCHAR2").HasMaxLength(2000).IsUnicode();
            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.BaseDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);

            #endregion

        }
    }
}
