using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Newtonsoft.Json;
using Simulator.Shared.Models;
using Simulator.Shared.Models.EntityModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Simulator.DbLayer.EF.Infrastructure.Configurations
{
    public class ConditionConfiguration : IEntityTypeConfiguration<Condition>
    {
        public void Configure(EntityTypeBuilder<Condition> builder)
        {
            builder.ToTable("Condition");
            builder.Property(m => m.Description).HasMaxLength(5000);
            //builder.HasIndex(m => new { m.ScenarioId, m.Description }).IsUnique();
            builder.Property(m => m.Operator).HasConversion<string>().HasMaxLength(50);
            builder.Property(m => m.KeyCell).HasConversion<string>().HasMaxLength(50);
            builder.Property(m => m.IsInclusive).HasDefaultValue(true);
            builder.Property(m => m.UserId);
            builder.Property(m => m.AreaId);
            builder.Property(m => m.State).HasConversion<string>().HasMaxLength(50);
            builder.HasMany(m => m.Conditions).WithOne(m => m.ParentCondition).HasForeignKey(m => m.ParentId).OnDelete(DeleteBehavior.ClientNoAction);
        }
    }
}