using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using System;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{
    public class ModuleApiStepClientConfiguration : IEntityTypeConfiguration<ModuleApiStepClient>
    {
        public void Configure(EntityTypeBuilder<ModuleApiStepClient> builder)
        {
            builder.HasKey(e => new { e.ModuleApiStepId, e.ClientId }).HasName("PK_dbo.ModuleApiStepClients");
            builder.Property(p => p.ModuleApiStepId).HasColumnType("VARCHAR2").HasMaxLength(40).HasConversion(v => v.ToString().ToUpper(), v => Guid.Parse(v.ToUpper()));

        }
    }
}
