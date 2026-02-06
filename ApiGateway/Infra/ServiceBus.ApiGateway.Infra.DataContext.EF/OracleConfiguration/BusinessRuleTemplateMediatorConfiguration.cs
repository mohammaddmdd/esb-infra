using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using System;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{
    public class BusinessRuleTemplateMediatorConfiguration : IEntityTypeConfiguration<BusinessRuleTemplateMediator>
    {
        public void Configure(EntityTypeBuilder<BusinessRuleTemplateMediator> builder)
        {
            builder.Property(p => p.Step).IsRequired();
            builder.Property(p => p.Id).HasColumnType("VARCHAR2").HasMaxLength(40).HasConversion(v => v.ToString().ToUpper(), v => Guid.Parse(v.ToUpper()));

        }
    }
}
