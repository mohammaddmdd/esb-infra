using Microsoft.EntityFrameworkCore;
using Simulator.Shared.Models.EntityModels;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Simulator.DbLayer.EF.Infrastructure.Configurations
{
    public class TemplateConfiguration : IEntityTypeConfiguration<Template>
    {
        public void Configure(EntityTypeBuilder<Template> builder)
        {
            builder.ToTable("Template");
            builder.Property(m => m.Name).HasMaxLength(500).IsRequired();
            builder.HasIndex(m => m.Name).IsUnique();
            builder.Property(a => a.Kind).HasConversion<string>().HasMaxLength(500).IsRequired();

            builder.HasMany(m => m.ModuleApis).WithOne(s => s.Template).HasForeignKey(a => a.TemplateId).OnDelete(DeleteBehavior.ClientNoAction);
            builder.HasMany(m => m.SPResponse).WithOne(s => s.Template).HasForeignKey(a => a.TemplateId).IsRequired().OnDelete(DeleteBehavior.ClientNoAction);
        }
    }
}
