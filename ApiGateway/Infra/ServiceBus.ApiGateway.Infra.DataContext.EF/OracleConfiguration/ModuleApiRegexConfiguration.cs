using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using System;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{
    class ModuleApiRegexConfiguration : IEntityTypeConfiguration<ModuleApiRegex>
    {
        public void Configure(EntityTypeBuilder<ModuleApiRegex> builder)
        {
            builder.Property(p => p.RegexInput).HasColumnType("VARCHAR2").IsUnicode().HasMaxLength(500);
            builder.Property(p => p.ReplacePattern).HasColumnType("VARCHAR2").IsUnicode().HasMaxLength(200);
            builder.Property(p => p.CreatedAt).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.UpdatedAt).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.HasOne(p => p.ModuleApi).WithMany(t => t.ModuleApiRegexes).HasForeignKey("ModuleApi_Id").IsRequired();
            builder.HasOne(p => p.RegexRoll).WithMany(t => t.ModuleApiRegexes).HasForeignKey("RegexRoll_Id").IsRequired();
            builder.Property(p => p.Id).HasColumnType("VARCHAR2").HasMaxLength(40).HasConversion(v => v.ToString().ToUpper(), v => Guid.Parse(v.ToUpper()));
            builder.ToTable("MODULEAPIREGEXES");
            builder.Property(p => p.IsActive).HasDefaultValue(true);
        }
    }
}
