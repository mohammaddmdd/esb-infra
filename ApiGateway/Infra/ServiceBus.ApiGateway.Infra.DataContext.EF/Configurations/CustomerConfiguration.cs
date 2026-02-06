using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    class CustomerConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.Property(p => p.Name).HasMaxLength(100).IsRequired();
            builder.Property(p => p.CreatedAt).HasColumnType("datetime").IsRequired().HasDefaultValueSql("CONVERT(DATETIME, '19000101')");
            builder.Property(p => p.UpdatedAt).HasColumnType("datetime").IsRequired().HasDefaultValueSql("CONVERT(DATETIME, '19000101')");
            builder.Property(p => p.RegisterDate).HasColumnType("datetime").IsRequired();
            builder.Property(p => p.CreatedBy).HasDefaultValueSql("0");
            builder.Property(p => p.UpdatedBy).HasDefaultValueSql("0");
            builder.Property(p => p.Version).HasDefaultValueSql("0");
            builder.HasMany(p => p.Clients)
                .WithOne(p => p.Customer)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
