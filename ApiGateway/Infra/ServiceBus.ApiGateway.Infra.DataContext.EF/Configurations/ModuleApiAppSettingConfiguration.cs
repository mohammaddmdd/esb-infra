using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    public class ModuleApiAppSettingConfiguration : IEntityTypeConfiguration<ModuleApiAppSetting>
    {
        public void Configure(EntityTypeBuilder<ModuleApiAppSetting> builder)
        {
            builder.HasKey(e => new { e.AppSettingId, e.ModuleApiId}).HasName("PK_dbo.ModuleApiAppSettings");

            //builder.HasMany(s => s.ModuleApiInputTypes)
            //    .WithOne(c => c.Bank).OnDelete(DeleteBehavior.NoAction);
        }
    }
}
