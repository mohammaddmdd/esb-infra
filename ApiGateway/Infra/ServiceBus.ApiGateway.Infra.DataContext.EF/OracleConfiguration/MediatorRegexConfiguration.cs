using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using System;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{

    class MediatorRegexConfiguration : IEntityTypeConfiguration<MediatorRegex>
    {
        public void Configure(EntityTypeBuilder<MediatorRegex> builder)
        {

            builder.ToTable("MEDIATORREGEXES");
            builder.Property(p => p.Id).HasColumnType("VARCHAR2").HasMaxLength(40).HasConversion(v => v.ToString().ToUpper(), v => Guid.Parse(v.ToUpper()));
            builder.Property(p => p.RegexInput).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.ReplacePattern).HasColumnType("VARCHAR2").HasMaxLength(200).IsUnicode();
            builder.Property(p => p.CreatedAt).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.UpdatedAt).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.HasOne(p => p.Mediator).WithMany(t => t.MediatorRegexs).HasForeignKey("Mediator_Id");
            builder.HasOne(p => p.RegexRoll).WithMany(t => t.MediatorRegexs).HasForeignKey("RegexRoll_Id");
            builder.Property(p => p.LogPort).HasDefaultValueSql("0");
            builder.Property(p => p.IsActive).HasDefaultValue(true);
        }
    }
}
