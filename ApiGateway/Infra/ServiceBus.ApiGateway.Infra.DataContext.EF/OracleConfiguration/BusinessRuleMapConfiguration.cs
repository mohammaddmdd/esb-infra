using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using System;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{
    public class BusinessRuleMapConfiguration : IEntityTypeConfiguration<BusinessRuleMap>
    {
        public void Configure(EntityTypeBuilder<BusinessRuleMap> builder)
        {

            builder.Property(p => p.Title).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.SpecialError).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.GeneralError).HasColumnType("NCLOB");
            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasDefaultValueSql("SYSTIMESTAMP");
            builder.Property(m => m.IsActive);
            builder.Property(p => p.Id).HasColumnType("VARCHAR2").HasMaxLength(40).HasConversion(v => v.ToString().ToUpper(), v => Guid.Parse(v.ToUpper()));
            builder.HasIndex(i => i.IsActive)
                .HasDatabaseName("IX_BusinessRuleModuleApiSubApiMap_IsActive").IsUnique(false);
            builder.HasIndex(m => m.IsOriginal)
                .HasDatabaseName("IX_BusinessRuleModuleApiSubApiMap_IsOriginal").IsUnique(false);

        }
    }
}
