using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using System;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{
    public class BusinessRuleTemplatePropConfiguration : IEntityTypeConfiguration<BusinessRuleTemplateProp>
    {
        public void Configure(EntityTypeBuilder<BusinessRuleTemplateProp> builder)
        {

            builder.Property(p => p.PropName).HasColumnType("VARCHAR2").HasMaxLength(50).IsRequired().IsUnicode();
            builder.Property(p => p.PropTitle).HasColumnType("VARCHAR2").HasMaxLength(50).IsRequired().IsUnicode();
            builder.HasMany(s => s.BusinessRuleItems);
            builder.Property(p => p.Id).HasColumnType("VARCHAR2").HasMaxLength(40).HasConversion(v => v.ToString().ToUpper(), v => Guid.Parse(v.ToUpper()));

        }
    }
}
