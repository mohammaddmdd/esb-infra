using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using System;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{
    public class EventBusTopicModuleApiConfiguration : IEntityTypeConfiguration<EventBusTopicModuleApi>
    {
        public void Configure(EntityTypeBuilder<EventBusTopicModuleApi> builder)
        {
            builder.HasIndex(t => new { t.EventBusTopicId, t.ModuleApiId }).IsUnique();
            builder.Property(p => p.GroupId).HasColumnType("VARCHAR2").HasMaxLength(800).IsRequired().IsUnicode();
            builder.Property(p => p.Id).HasColumnType("VARCHAR2").HasMaxLength(40).HasConversion(v => v.ToString().ToUpper(), v => Guid.Parse(v.ToUpper()));
        }
    }
}
