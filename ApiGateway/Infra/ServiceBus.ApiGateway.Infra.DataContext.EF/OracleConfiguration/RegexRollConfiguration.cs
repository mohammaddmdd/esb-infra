using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using System;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{
    class RegexRollConfiguration : IEntityTypeConfiguration<RegexRoll>
    {
        public void Configure(EntityTypeBuilder<RegexRoll> builder)
        {
            builder.Property(p => p.Name).HasColumnType("VARCHAR2").HasMaxLength(500).IsRequired().IsUnicode();
            builder.Property(p => p.Pattern).HasColumnType("VARCHAR2").HasMaxLength(3998);
            builder.Property(p => p.Description).HasColumnType("VARCHAR2").HasMaxLength(2000);
            builder.Property(p => p.CreatedAt).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.UpdatedAt).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.Id).HasColumnType("VARCHAR2").HasMaxLength(40).HasConversion(v => v.ToString().ToUpper(), v => Guid.Parse(v.ToUpper()));
            builder.HasMany(s => s.ModuleApiRegexes)
                .WithOne(c => c.RegexRoll).OnDelete(DeleteBehavior.NoAction);

        }
    }
}
