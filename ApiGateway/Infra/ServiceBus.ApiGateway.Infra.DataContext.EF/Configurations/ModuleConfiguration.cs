using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using System;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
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

            builder.Property(a => a.Name).HasMaxLength(100).IsRequired(); 
            builder.Property(a => a.SoapTargetNamespace).HasColumnType("varchar(200)"); 
            builder.Property(a => a.ModuleSection).HasColumnType("varchar(200)").IsRequired(); 
            builder.Property(a => a.AuthenticationSchema).HasColumnType("varchar(500)").IsRequired();
            builder.Property(a => a.WsdlPath).HasMaxLength(200); 
            builder.Property(a => a.Name).HasMaxLength(100); 
        
            builder.Property(p => p.CreatedAt).HasColumnType("datetime").HasDefaultValueSql("getdate()").IsRequired();
            builder.Property(p => p.UpdatedAt).HasColumnType("datetime").HasDefaultValueSql("getdate()").IsRequired();
            builder.Property(p => p.CreatedBy).HasDefaultValue("0");
            builder.Property(p => p.UpdatedBy).HasDefaultValue("0");
            builder.Property(p => p.Version).HasDefaultValue("0");
			builder.Property(a => a.BufferBigSizeReq).IsRequired(true);

		}
    }
}