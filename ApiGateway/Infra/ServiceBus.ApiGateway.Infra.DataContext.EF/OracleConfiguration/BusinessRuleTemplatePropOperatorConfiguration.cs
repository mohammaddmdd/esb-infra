using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using System;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{
    public class BusinessRuleTemplatePropOperatorConfiguration : IEntityTypeConfiguration<BusinessRuleTemplatePropOperator>
    {
        public void Configure(EntityTypeBuilder<BusinessRuleTemplatePropOperator> builder)
        {
            builder.Property(p => p.Id).HasColumnType("VARCHAR2").HasMaxLength(40).HasConversion(v => v.ToString().ToUpper(), v => Guid.Parse(v.ToUpper()));
            builder.Property(p => p.Title).HasColumnType("VARCHAR2").HasMaxLength(50).IsRequired().IsUnicode();
            builder.Property(p => p.InputType);
            builder.Property(p => p.Name).HasColumnType("VARCHAR2").HasMaxLength(2000);
            builder.HasMany(s => s.BusinessRuleItems);
            builder.HasMany(p => p.BusinessRuleItems)
                .WithOne(p => p.BusinessRuleTemplatePropOperator)
                .OnDelete(DeleteBehavior.NoAction);

        }
    }
}
