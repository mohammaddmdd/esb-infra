using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Simulator.Shared.Models.EntityModels;

namespace Simulator.DbLayer.EF.Infrastructure.Configurations
{
    public class ModuleConfiguration : IEntityTypeConfiguration<Module>
    {
        public void Configure(EntityTypeBuilder<Module> builder)
        {
            builder.ToTable("Module");
            builder.HasIndex(m => new { m.Name, m.AreaId, m.State }).IsUnique();
            builder.Property(m => m.Name).HasMaxLength(500).IsRequired();
            builder.Property(m => m.Description).HasMaxLength(4000);
            builder.Property(m => m.State).HasConversion<string>().HasMaxLength(50);
            builder.Property(m => m.UserId);
            builder.Property(m => m.AreaId);
            builder.HasMany(m => m.ModuleApis).WithOne(a => a.ApiModule).HasForeignKey(a => a.ModuleId).IsRequired().OnDelete(DeleteBehavior.ClientNoAction);
        }
    }
}