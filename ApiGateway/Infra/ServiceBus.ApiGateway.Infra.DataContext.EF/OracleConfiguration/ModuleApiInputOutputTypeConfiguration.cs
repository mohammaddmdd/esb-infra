using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using System;
using System.Text;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{
    public class ModuleApiInputOutputTypeConfiguration : IEntityTypeConfiguration<ModuleApiInputOutputType>
    {

        public void Configure(EntityTypeBuilder<ModuleApiInputOutputType> builder)
        {

            builder.Property(p => p.Description).HasColumnType("VARCHAR2").HasMaxLength(2000);
            builder.HasIndex(m => m.IsActive)
                .HasDatabaseName("IX_ModuleApiInputOutputType_IsActive").IsUnique(false);
            builder.HasIndex(m => m.IsOutput)
                .HasDatabaseName("IX_ModuleApiInputOutputType_IsOutput").IsUnique(false);
            builder.Property(p => p.CreatedAt).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.UpdatedAt).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.IsOutput).HasDefaultValueSql("0");
            builder.Property(p => p.Id).HasColumnType("VARCHAR2").HasMaxLength(40).HasConversion(v => v.ToString().ToUpper(), v => Guid.Parse(v.ToUpper()));
            builder.Property(p => p.BankId).HasColumnType("VARCHAR2").HasMaxLength(40).HasConversion(v => v.ToString().ToUpper(), v => Guid.Parse(v.ToUpper()));
            //builder.Property(p => p.Dll).HasColumnType("CLOB").HasConversion(v => v.ToString(), v => Encoding.ASCII.GetBytes(v));
            builder.Property(p => p.Dll).HasColumnType("BLOB");
            builder.Property(p => p.Cs).HasColumnType("NCLOB");

        }
    }
}
