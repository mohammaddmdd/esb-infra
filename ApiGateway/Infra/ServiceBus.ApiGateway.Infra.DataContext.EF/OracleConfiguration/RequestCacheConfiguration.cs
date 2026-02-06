using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using System;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{
    public class RequestCacheConfiguration : IEntityTypeConfiguration<RequestCache>
    {
        public void Configure(EntityTypeBuilder<RequestCache> builder)
        {
            builder.Property(p => p.CacheKey).HasColumnType("VARCHAR2").HasMaxLength(500).IsRequired().IsUnicode();
            builder.Property(p => p.RequestId).HasColumnType("VARCHAR2").HasMaxLength(250).IsRequired().IsUnicode();
            builder.Property(p => p.ContentType).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.ResponsHeader).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.ExpireDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.UpdatedAt).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.CreatedAt).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.Id).HasColumnType("VARCHAR2").HasMaxLength(40).HasConversion(v => v.ToString().ToUpper(), v => Guid.Parse(v.ToUpper()));
            builder.Property(p => p.ResponseBody).HasColumnType("NCLOB");
            builder.Property(p => p.RequestBody).HasColumnType("NCLOB");

            builder.HasIndex(m => m.ExpireDateTime)
                .HasDatabaseName("IX_RequestCache_ExpireDateTime").IsUnique(false);

            builder.HasIndex(m => m.CacheKey)
                .HasDatabaseName("IX_RequestCache_CacheKey").IsUnique(false);
        }
    }
}