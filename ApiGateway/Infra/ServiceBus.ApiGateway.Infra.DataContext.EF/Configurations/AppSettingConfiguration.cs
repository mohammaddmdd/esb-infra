using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    public class AppSettingConfiguration : IEntityTypeConfiguration<AppSetting>
    {
        public void Configure(EntityTypeBuilder<AppSetting> builder)
        {
            builder.HasKey(p => p.Id).HasName("PK_dbo.AppSettings");
            builder.HasIndex(a => a.Key)
                .HasDatabaseName("IX_AppSetting_Key").IsUnique(true);
            builder.Property(p => p.Key).HasMaxLength(100).IsRequired().IsUnicode();
            builder.Property(p => p.Value).IsUnicode(); 
            builder.Property(p => p.Group).HasMaxLength(500).IsUnicode();
            builder.Property(p => p.Description).HasMaxLength(500).IsUnicode();
            builder.Property(p => p.IsEncrypted).IsRequired();
            builder.Property(p => p.ConfigType).HasDefaultValue<ConfigType>(ConfigType.Operation);

            builder.HasMany(s => s.ModuleApiAppSettings)
                .WithOne(c => c.AppSetting).OnDelete(DeleteBehavior.NoAction);
        }
    }
}
