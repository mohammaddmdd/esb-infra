using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    public class BankBinConfiguration : IEntityTypeConfiguration<BankBin>
    {
        public void Configure(EntityTypeBuilder<BankBin> builder)
        {
            builder.Property(a => a.Bin).IsRequired();
            builder.HasIndex(m => m.Bin).HasDatabaseName("IX_BankBin_Bin").IsUnique(true);
            builder.Property(a => a.FaName).HasMaxLength(100).IsRequired();
            builder.Property(a => a.EnName).HasColumnType("varchar(100)").IsRequired();
        }
    }
}
