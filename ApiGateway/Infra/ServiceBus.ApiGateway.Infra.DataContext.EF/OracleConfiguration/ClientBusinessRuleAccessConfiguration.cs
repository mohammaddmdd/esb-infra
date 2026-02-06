using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{
    public class ClientBusinessRuleAccessConfiguration : IEntityTypeConfiguration<ClientBusinessRuleAccess>
    {
        public void Configure(EntityTypeBuilder<ClientBusinessRuleAccess> builder)
        {
            builder.HasKey(p => p.Id).HasName("PK_dbo.ClientBusinessRuleAccesses");
            builder.Property(p => p.Id).HasColumnType("VARCHAR2").HasMaxLength(40).HasConversion(v => v.ToString().ToUpper(), v => Guid.Parse(v.ToUpper()));
            builder.Property(p => p.ParentId);
            builder.Property(p => p.ChildId);
            builder.Property(p => p.CanRead).IsRequired();
            builder.Property(p => p.CanCreate).IsRequired();
            builder.Property(p => p.CanUpdate).IsRequired();
            builder.Property(p => p.CanUpdateMetaData).IsRequired();
            builder.Property(p => p.CanDelete).IsRequired();
        }
    }
}
