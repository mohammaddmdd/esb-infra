using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    public class SoapModuleApiReplaceItemConfiguration : IEntityTypeConfiguration<SoapModuleApiReplaceItem>
    {
        public void Configure(EntityTypeBuilder<SoapModuleApiReplaceItem> builder)
        {
            builder.HasOne(x => x.ModuleApi)
                  .WithMany(x => x.SoapModuleApiReplaceItems)
                  .HasForeignKey(x => x.ModuleApiId)
                  .OnDelete(DeleteBehavior.Cascade).IsRequired();

            builder.HasIndex(a => new { a.ItemRoute, a.ModuleApiId })
                  .HasDatabaseName("IX_ItemRoute&ModuleApiId").IsUnique();

            builder.Property(p => p.ItemRoute).HasColumnType("varchar(400)").IsRequired();
            builder.Property(p => p.ReplaceName).HasColumnType("varchar(50)").IsRequired();
            builder.Property(p => p.CreatedAt).HasColumnType("datetime").IsRequired().HasDefaultValueSql("getdate()"); 
            builder.Property(p => p.UpdatedAt).HasColumnType("datetime").IsRequired().HasDefaultValueSql("getdate()");
            builder.Property(p => p.CreatedBy).HasDefaultValueSql("0"); 
            builder.Property(p => p.UpdatedBy).HasDefaultValueSql("0");
            builder.Property(p => p.Version).HasDefaultValueSql("0");
        }
    }
}
