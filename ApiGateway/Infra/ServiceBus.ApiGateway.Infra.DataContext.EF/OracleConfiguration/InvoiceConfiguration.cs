using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{
    class InvoiceConfiguration : IEntityTypeConfiguration<Invoice>
    {
        public void Configure(EntityTypeBuilder<Invoice> builder)
        {

            builder.Property(p => p.CreatedAt).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired().HasDefaultValueSql("LOCALTIMESTAMP");
            builder.Property(p => p.UpdatedAt).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired().HasDefaultValueSql("LOCALTIMESTAMP");
            builder.Property(p => p.FromDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.ToDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.CreatedBy).HasDefaultValueSql("0");
            builder.Property(p => p.UpdatedBy).HasDefaultValueSql("0");
            builder.Property(p => p.Version).HasDefaultValueSql("0");
            builder.Property(p => p.AgreedCost).HasDefaultValueSql("0");
        }
    }
}