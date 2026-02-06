using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using System;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    class MediatorConfiguration : IEntityTypeConfiguration<Mediator>
    {
        public void Configure(EntityTypeBuilder<Mediator> builder)
        {

            builder.Property(p => p.Name).HasMaxLength(500).IsRequired().IsUnicode();
            builder.Property(p => p.NameSpace).HasMaxLength(500).IsUnicode().IsRequired();
            builder.Property(p => p.AttachPath).HasMaxLength(500).IsUnicode();
            builder.HasOne(p => p.RequestEndPoint)
                .WithMany(t => t.Mediators).HasForeignKey("RequestEndPoint_Id");

            builder.Property(p => p.CreatedAt).HasColumnType("datetime").IsRequired();
            builder.Property(p => p.UpdatedAt).HasColumnType("datetime").IsRequired();
            builder.Property(p => p.ModifyDate).HasColumnType("datetime");
            builder.Property(p => p.SkipProviderErrors).HasDefaultValueSql("0");
            builder.Property(p => p.MediatorType).HasDefaultValueSql("0");
            builder.Property(p => p.RequestTimeout).HasDefaultValueSql("0");
            builder.Property(p => p.Zone).HasColumnType("varchar(100)").IsRequired(true).HasDefaultValue("Dmz");
            builder.Property(p => p.UsingVersion).HasColumnType("varchar(10)");

            builder.HasMany(p => p.BusinessRuleTemplateMediators)
                .WithOne(p => p.Mediator).OnDelete(DeleteBehavior.NoAction);

        }
    }
}
