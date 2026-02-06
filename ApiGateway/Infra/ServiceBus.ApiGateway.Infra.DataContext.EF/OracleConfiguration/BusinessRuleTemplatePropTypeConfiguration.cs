using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using System;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{
    public class BusinessRuleTemplatePropTypeConfiguration : IEntityTypeConfiguration<BusinessRuleTemplatePropType>
    {

        public void Configure(EntityTypeBuilder<BusinessRuleTemplatePropType> builder)
        {
            builder.Property(p => p.Id).HasColumnType("VARCHAR2").HasMaxLength(40).HasConversion(v => v.ToString().ToUpper(), v => Guid.Parse(v.ToUpper()));
            builder.Property(p => p.Name).HasColumnType("VARCHAR2").HasMaxLength(50).IsRequired().IsUnicode();
            builder.Property(p => p.Title).HasColumnType("VARCHAR2").HasMaxLength(50).IsRequired().IsUnicode();

            builder.HasMany(s => s.BusinessRuleTemplatePropOperators)
                .WithOne(c => c.BusinessRuleTemplatePropType);

            builder.HasMany(s => s.BusinessRuleTemplateProps)
                .WithOne(c => c.BusinessRuleTemplatePropType)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }

}
