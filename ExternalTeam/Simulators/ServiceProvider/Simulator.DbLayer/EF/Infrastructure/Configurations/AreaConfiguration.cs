using Microsoft.EntityFrameworkCore;
using Simulator.Shared.Models.EntityModels;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Simulator.DbLayer.EF.Infrastructure.Configurations
{
    public class AreaConfiguration : IEntityTypeConfiguration<Area>
    {
        public void Configure(EntityTypeBuilder<Area> builder)
        {
            builder.ToTable("Area");
            builder.Property(m => m.Name).HasMaxLength(50).IsRequired();
            builder.HasIndex(m => m.Name).IsUnique();

            builder.HasMany(s => s.Users).WithOne(s => s.Area).HasForeignKey(a => a.AreaId).IsRequired().OnDelete(DeleteBehavior.ClientNoAction);
            builder.HasMany(m => m.Conditions).WithOne(s => s.Area).HasForeignKey(a => a.AreaId).IsRequired().OnDelete(DeleteBehavior.ClientNoAction);
            builder.HasMany(m => m.Scenarios).WithOne(s => s.Area).HasForeignKey(a => a.AreaId).IsRequired().OnDelete(DeleteBehavior.ClientNoAction);
            builder.HasMany(m => m.ModuleApis).WithOne(s => s.Area).HasForeignKey(a => a.AreaId).IsRequired().OnDelete(DeleteBehavior.ClientNoAction);
            builder.HasMany(m => m.Modules).WithOne(s => s.Area).HasForeignKey(a => a.AreaId).IsRequired().OnDelete(DeleteBehavior.ClientNoAction);
        }
    }
}
