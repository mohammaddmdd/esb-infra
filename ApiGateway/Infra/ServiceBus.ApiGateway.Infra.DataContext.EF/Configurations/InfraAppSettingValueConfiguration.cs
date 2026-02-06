using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
	public class InfraAppSettingValueConfiguration : IEntityTypeConfiguration<InfraAppSettingValue>
	{
		public void Configure(EntityTypeBuilder<InfraAppSettingValue> builder)
		{
			builder.HasKey(p => p.Id).HasName("PK_dbo.InfraAppSettingValues");
			builder.Property(p => p.Id).HasDefaultValueSql("NEWSEQUENTIALID()");
			builder.Property(p => p.Value);
            builder.Property(p => p.Bank_Name).HasMaxLength(200).IsRequired().IsUnicode();
            builder.Property(p => p.InsertDate).HasColumnType("datetime");
            builder.Property(p => p.IsEnabled).ValueGeneratedNever().HasDefaultValue<bool>(true).IsRequired();

            builder.HasIndex(m => new { m.InfraAppSettingId, m.Bank_Name, m.Node_Key })
                .HasDatabaseName("IX_InfraAppSettingId_BankName_NodeKey").IsUnique();
        }
    }
}
