using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Simulator.Shared.Models.EntityModels;

namespace Simulator.DbLayer.EF.Infrastructure.Configurations
{
    public class ScenarioConfiguration : IEntityTypeConfiguration<Scenario>
    {
        public void Configure(EntityTypeBuilder<Scenario> builder)
        {
            builder.ToTable("Scenario");
            builder.Property(s => s.Name).HasMaxLength(50).IsRequired();
            builder.Property(s => s.ResponseHeader).HasMaxLength(4000);
            builder.HasIndex(s => new { s.Name, s.ModuleApiId, s.AreaId, s.State }).IsUnique();
            builder.Property(m => m.Description).HasMaxLength(4000);
            builder.Property(s => s.ContentType).HasMaxLength(100);
            builder.HasIndex(s => s.ContentType);
            builder.Property(s => s.State).HasConversion<string>().HasMaxLength(50);
            builder.Property(m => m.UserId);
            builder.Property(m => m.AreaId);
            builder.HasMany(s => s.Conditions).WithOne(s => s.ConditionScenario).HasForeignKey(a => a.ScenarioId).IsRequired().OnDelete(DeleteBehavior.ClientNoAction);
        }
    }
}