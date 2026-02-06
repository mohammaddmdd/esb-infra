using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    class ModuleApiRegexConfiguration : IEntityTypeConfiguration<ModuleApiRegex>
    {
        public void Configure(EntityTypeBuilder<ModuleApiRegex> builder)
        {
            builder.Property(p => p.RegexInput).IsUnicode().HasMaxLength(500);
            builder.Property(p => p.ReplacePattern).IsUnicode().HasMaxLength(200);
            builder.Property(p => p.CreatedAt).HasColumnType("datetime").IsRequired();
            builder.Property(p => p.UpdatedAt).HasColumnType("datetime").IsRequired();
            builder.HasOne(p => p.ModuleApi).WithMany(t=>t.ModuleApiRegexes).HasForeignKey("ModuleApi_Id");
            builder.HasOne(p => p.RegexRoll).WithMany(t => t.ModuleApiRegexes).HasForeignKey("RegexRoll_Id");
            builder.Property(p => p.IsActive).HasDefaultValue(true);
        }
    }
}
