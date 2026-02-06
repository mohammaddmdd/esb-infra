using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using System;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{
    public class BusinessRuleConfiguration : IEntityTypeConfiguration<BusinessRule>
    {
        public void Configure(EntityTypeBuilder<BusinessRule> builder)
        {
            builder.Property(p => p.Id).HasColumnType("VARCHAR2").HasMaxLength(40).HasConversion(v => v.ToString().ToUpper(), v => Guid.Parse(v.ToUpper()));
            builder.Property(p => p.Title).HasColumnType("VARCHAR2").HasMaxLength(200).IsRequired().IsUnicode();
            builder.Property(p => p.SpecialError).HasColumnType("NCLOB");
            builder.Property(p => p.GeneralError).HasColumnType("NCLOB");
            builder.HasIndex(m => m.IsActive)
                .HasDatabaseName("IX_BusinessRule_IsActive").IsUnique(false);
            builder.HasMany(s => s.BusinessRuleItems)
                .WithOne(c => c.BusinessRule).OnDelete(DeleteBehavior.NoAction);
            builder.HasMany(s => s.BusinessRuleMaps)
                .WithOne(c => c.BusinessRule);
            builder.HasMany(s => s.BusinessRuleOutputTypes)
                .WithOne(c => c.BusinessRule).OnDelete(DeleteBehavior.NoAction);
        }
    }
}
