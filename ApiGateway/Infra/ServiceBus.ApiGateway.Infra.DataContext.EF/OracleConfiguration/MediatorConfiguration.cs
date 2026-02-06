using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using System;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{
    class MediatorConfiguration : IEntityTypeConfiguration<Mediator>
    {
        public void Configure(EntityTypeBuilder<Mediator> builder)
        {

            builder.Property(p => p.Name).HasColumnType("VARCHAR2").HasMaxLength(500).IsRequired().IsUnicode();
            builder.Property(p => p.NameSpace).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode().IsRequired();
            builder.Property(p => p.AttachPath).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.HasOne(p => p.RequestEndPoint).WithMany(t => t.Mediators).HasForeignKey("RequestEndPoint_Id");
            builder.Property(p => p.Id).HasColumnType("VARCHAR2").HasMaxLength(40).HasConversion(v => v.ToString().ToUpper(), v => Guid.Parse(v.ToUpper()));
            builder.Property(p => p.CreatedAt).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.UpdatedAt).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.ModifyDate).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.SkipProviderErrors).HasDefaultValueSql("0");
            builder.Property(p => p.MediatorType).HasDefaultValueSql("0");
            builder.Property(p => p.RequestTimeout).HasDefaultValueSql("0");
            builder.Property(p => p.UsingVersion).HasColumnType("VARCHAR2").HasMaxLength(10);
            builder.Property(p => p.Zone).HasColumnType("VARCHAR2").HasMaxLength(100).IsRequired(true).HasDefaultValue("Dmz");

            builder.HasMany(p => p.BusinessRuleTemplateMediators)
                .WithOne(p => p.Mediator).OnDelete(DeleteBehavior.NoAction);

        }
    }

}
