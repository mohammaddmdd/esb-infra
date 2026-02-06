using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using System;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{
    public class BusinessRuleItemConfiguration : IEntityTypeConfiguration<BusinessRuleItem>
    {
        public void Configure(EntityTypeBuilder<BusinessRuleItem> builder)
        {
            //builder.HasIndex(p => p.Id).HasDatabaseName("PK_dbo.BusinessRuleItems");
            builder.Property(p => p.Id).HasColumnType("VARCHAR2").HasMaxLength(40).HasConversion(v => v.ToString().ToUpper(), v => Guid.Parse(v.ToUpper()));
            builder.Property(p => p.InputPlace).IsRequired();
            builder.Property(p => p.InputSelectorString).HasColumnType("VARCHAR2").HasMaxLength(500).IsRequired().IsUnicode();
            builder.Property(p => p.ExpectedValue).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.SpecificError).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.DeletePath).HasColumnType("VARCHAR2").HasMaxLength(500);
            builder.Property(p => p.IsMandetory).IsRequired().HasDefaultValue(false);
            builder.Property(p => p.IsActive).IsRequired().ValueGeneratedNever().HasDefaultValue(true);
        }
    }
}

