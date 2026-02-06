using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using System;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{
    public class BusinessRuleTemplatePropTypeMapConfiguration : IEntityTypeConfiguration<BusinessRuleTemplatePropTypeMap>
    {
        public void Configure(EntityTypeBuilder<BusinessRuleTemplatePropTypeMap> builder)
        {
            builder.HasKey(p => p.Id).HasName("PK_BusinessRuleTemplatePropTypeMaps");
            //builder.HasIndex(m => m.Id)
            //   .HasDatabaseName("PK_dbo.BusinessRuleTemplatePropTypeMaps");
            builder.Property(p => p.Id).HasColumnType("VARCHAR2").HasMaxLength(40).HasConversion(v => v.ToString().ToUpper(), v => Guid.Parse(v.ToUpper()));
        }
    }
}
