using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using System;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{
    public class BusinessRuleOutputTypeConfiguration : IEntityTypeConfiguration<BusinessRuleOutputType>
    {
        public void Configure(EntityTypeBuilder<BusinessRuleOutputType> builder)
        {
            //builder.HasIndex(p => p.Id).HasDatabaseName("PK_dbo.BusinessRuleOutputTypes");
            builder.Property(p => p.Items).HasColumnType("NCLOB");
            builder.Property(p => p.Id).HasColumnType("VARCHAR2").HasMaxLength(40).HasConversion(v => v.ToString().ToUpper(), v => Guid.Parse(v.ToUpper()));
            builder.HasIndex(m => m.IsBlackList)
                .HasDatabaseName("IX_BusinessRuleOutputType_IsBlackList").IsUnique(false);

        }
    }
}
