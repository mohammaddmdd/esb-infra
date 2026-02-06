using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
	public class InfraAppSettingConfiguration : IEntityTypeConfiguration<InfraAppSetting>
	{
		public void Configure(EntityTypeBuilder<InfraAppSetting> builder)
		{
			builder.HasKey(p => p.Id).HasName("PK_dbo.InfraAppSettings");
			builder.Property(p => p.Id).HasDefaultValueSql("NEWSEQUENTIALID()");
			builder.Property(p => p.Path).HasMaxLength(2000).IsUnicode().IsRequired();
			builder.Property(p => p.Description).HasMaxLength(2000);
			builder.Property(p => p.App_Name).HasMaxLength(500).IsRequired().IsUnicode();
			builder.Property(p => p.Using_Version);
            builder.Property(p => p.InsertDate).HasColumnType("datetime");

			builder.HasIndex(m => new { m.Path, m.App_Name, m.Using_Version })
                        .HasDatabaseName("IX_Path_AppName_UsingVersion").IsUnique();

            builder.HasMany(s => s.InfraAppSettingValues)
                .WithOne(c => c.InfraAppSetting).OnDelete(DeleteBehavior.Cascade)
                .HasForeignKey(s => s.InfraAppSettingId);

        }
	}
}
