using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
	public class BankVersionConfiguration : IEntityTypeConfiguration<BankVersion>
	{
		public void Configure(EntityTypeBuilder<BankVersion> builder)
		{
			builder.HasKey(p => p.Id).HasName("PK_dbo.BankVersions");
			builder.Property(p => p.Id).HasDefaultValueSql("NEWSEQUENTIALID()");
            builder.Property(p => p.InsertDate).HasColumnType("datetime");
            builder.Property(p => p.Using_Version).IsRequired().IsUnicode();
            builder.Property(p => p.Description).HasMaxLength(500);
            builder.Property(p => p.Bank_Name).HasMaxLength(200).IsRequired().IsUnicode();

            builder.HasIndex(m => new { m.Id, m.Using_Version, m.Bank_Name })
            .HasDatabaseName("IX_Id_UsingVersion_Name").IsUnique();
        }
	}
}
