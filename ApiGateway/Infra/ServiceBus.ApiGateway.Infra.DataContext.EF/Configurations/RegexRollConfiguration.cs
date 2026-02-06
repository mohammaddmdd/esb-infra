using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using System;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    class RegexRollConfiguration : IEntityTypeConfiguration<RegexRoll>
    {
        public void Configure(EntityTypeBuilder<RegexRoll> builder)
        {
            builder.Property(p => p.Name).HasMaxLength(500).IsRequired();
            builder.Property(p => p.Pattern).HasColumnType("varchar").HasMaxLength(3999).IsRequired();
            builder.Property(p => p.Description).HasMaxLength(3999);
            builder.Property(p => p.CreatedAt).HasColumnType("datetime").IsRequired();
            builder.Property(p => p.UpdatedAt).HasColumnType("datetime").IsRequired();
            builder.Property(p => p.Id).HasDefaultValueSql("NEWSEQUENTIALID()"); 

            builder.HasMany(s => s.ModuleApiRegexes)
                .WithOne(c => c.RegexRoll).OnDelete(DeleteBehavior.NoAction);

        }
    }
}
