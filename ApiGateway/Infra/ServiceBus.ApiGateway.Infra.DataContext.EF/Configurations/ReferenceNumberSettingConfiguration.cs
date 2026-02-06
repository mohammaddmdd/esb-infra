using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    public class ReferenceNumberSettingConfiguration : IEntityTypeConfiguration<ReferenceNumberSetting>
    {
        public void Configure(EntityTypeBuilder<ReferenceNumberSetting> builder)
        {
            builder.HasKey(p => p.Id).HasName("PK_dbo.ReferenceNumberSettings");
            builder.Property(p => p.Id).HasDefaultValueSql("NEWSEQUENTIALID()");
            builder.Property(p => p.LastUpdate).HasColumnType("datetime").IsRequired();
            builder.Property(p => p.Name).IsUnicode().HasMaxLength(200).IsRequired();
            builder.Property(p => p.Description).HasMaxLength(2000);
            builder.HasIndex(h => h.Name).HasDatabaseName("IX_ReferenceNumberSetting_Name").IsUnique(true);
            builder.HasIndex(h => h.IsActive).HasDatabaseName("IX_IsActive");
        }
    }
}
