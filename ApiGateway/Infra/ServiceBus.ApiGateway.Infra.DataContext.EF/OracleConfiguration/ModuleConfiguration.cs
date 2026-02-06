using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{
    public class ModuleConfiguration : IEntityTypeConfiguration<Module>
    {
        public void Configure(EntityTypeBuilder<Module> builder)
        {
            builder.HasIndex(a => a.ModuleSection)
                .IsUnique();

            builder.HasMany(s => s.ModuleApis)
                .WithOne(c => c.Module)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(s => s.ModuleEndPoints)
                .WithOne(c => c.Api)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(s => s.Headers)
                .WithOne(c => c.Module)
                .OnDelete(DeleteBehavior.NoAction);
            builder.HasMany(s => s.Subscriptions)
                .WithOne(c => c.Module)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasMany(s => s.StaticValues)
                .WithOne(c => c.Module)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Property(a => a.Name).HasColumnType("VARCHAR2").HasMaxLength(100).IsRequired().IsUnicode();
            builder.Property(a => a.SoapTargetNamespace).HasColumnType("VARCHAR2").HasMaxLength(200).IsUnicode();
            builder.Property(a => a.ModuleSection).HasColumnType("VARCHAR2").HasMaxLength(200).IsRequired();
            builder.Property(a => a.WsdlPath).HasColumnType("VARCHAR2").HasMaxLength(200).IsUnicode();
            builder.Property(a => a.Name).HasColumnType("VARCHAR2").HasMaxLength(100);
            builder.Property(a => a.AuthenticationSchema).HasColumnType("VARCHAR2").HasMaxLength(500).IsRequired();
            builder.Property(p => p.CreatedAt).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired().HasDefaultValueSql("LOCALTIMESTAMP");
            builder.Property(p => p.UpdatedAt).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired().HasDefaultValueSql("LOCALTIMESTAMP");
            builder.Property(p => p.CreatedBy).HasDefaultValue("0");
            builder.Property(p => p.UpdatedBy).HasDefaultValue("0");
            builder.Property(p => p.Version).HasDefaultValue("0");
			builder.Property(p => p.BufferBigSizeReq).IsRequired(true);
		}
    }
}