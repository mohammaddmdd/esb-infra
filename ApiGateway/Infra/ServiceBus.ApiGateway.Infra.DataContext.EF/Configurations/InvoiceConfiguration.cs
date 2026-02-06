using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    class InvoiceConfiguration : IEntityTypeConfiguration<Invoice>
    {
        public void Configure(EntityTypeBuilder<Invoice> builder)
        {
         
            builder.Property(p => p.CreatedAt).HasColumnType("datetime").IsRequired().HasDefaultValueSql("CONVERT(DATETIME, '19000101')");
            builder.Property(p => p.UpdatedAt).HasColumnType("datetime").IsRequired().HasDefaultValueSql("CONVERT(DATETIME, '19000101')");
            builder.Property(p => p.FromDate).HasColumnType("datetime").IsRequired();
            builder.Property(p => p.ToDate).HasColumnType("datetime").IsRequired();
            builder.Property(p => p.CreatedBy).HasDefaultValueSql("0");
            builder.Property(p => p.UpdatedBy).HasDefaultValueSql("0");
            builder.Property(p => p.Version).HasDefaultValueSql("0");
            builder.Property(p => p.AgreedCost).HasDefaultValueSql("0");
        }
    }
}