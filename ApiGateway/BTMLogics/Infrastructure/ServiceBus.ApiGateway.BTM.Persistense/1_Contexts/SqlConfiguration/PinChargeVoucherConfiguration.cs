using BTM.Domain.PinChargePurchaseTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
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
                .HasName("IX_PinChargeVoucher_InsertDate");

            builder
               .HasIndex(a => new { a.BaseDateTime })
               .HasName("IX_PinChargeVoucher_BaseDateTime");

            builder.Property(p => p.Pin).HasMaxLength(2000);
            builder.Property(p => p.Serial).HasMaxLength(2000);

            #endregion

        }
    }
}
