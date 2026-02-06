using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    public class SubscriptionConfiguration : IEntityTypeConfiguration<Subscription>
    {
        public void Configure(EntityTypeBuilder<Subscription> builder)
        {
            builder.HasIndex(a => new { a.ClientId , a.ModuleId })
                 .HasDatabaseName("IX_ClientId&ApiId").IsUnique();

            builder.HasMany(p => p.SubscriptionApis)
                .WithOne(s => s.Subscription)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasMany(p => p.SubscriptionEndpoints)
                .WithOne(s => s.Subscription)
                .OnDelete(DeleteBehavior.NoAction);
            builder.HasMany(p => p.SubscriptionIpLimitations)
                .WithOne(s => s.Subscription)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasMany(s => s.StaticValues)
                .WithOne(c => c.Subscription)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Property(p => p.CreatedAt).HasColumnType("datetime").HasDefaultValueSql("getdate()").IsRequired();
            builder.Property(p => p.UpdatedAt).HasColumnType("datetime").HasDefaultValueSql("getdate()").IsRequired();
            builder.Property(p => p.CreatedBy).HasDefaultValue("0");
            builder.Property(p => p.UpdatedBy).HasDefaultValue("0");
            builder.Property(p => p.Version).HasDefaultValue("0");
            builder.Property(p => p.IsActive).HasDefaultValue<bool>(false);
        }
    }
}
