using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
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
                .HasDatabaseName("IX_ItemRoute_ModuleApiId").IsUnique();

            builder.Property(p => p.ItemRoute).HasColumnType("VARCHAR2").HasMaxLength(400).IsRequired();
            builder.Property(p => p.ReplaceName).HasColumnType("VARCHAR2").HasMaxLength(50).IsRequired();
            builder.Property(p => p.CreatedAt).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired().HasDefaultValueSql("LOCALTIMESTAMP");
            builder.Property(p => p.UpdatedAt).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired().HasDefaultValueSql("LOCALTIMESTAMP");
            builder.Property(p => p.CreatedBy).HasDefaultValueSql("0");
            builder.Property(p => p.UpdatedBy).HasDefaultValueSql("0");
            builder.Property(p => p.Version).HasDefaultValueSql("0");
        }
    }
}
