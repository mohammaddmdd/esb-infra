using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using File = ServiceBus.ApiGateway.Core.Business.Entities.File;


namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{
    public class FileConfiguration : IEntityTypeConfiguration<File>
    {
        public void Configure(EntityTypeBuilder<File> builder)
        {
            builder.HasKey(p => p.Id).HasName("PK_dbo.File");
            builder.HasIndex(p => new { p.Path, p.Filename, p.VersionFile }, "IX_File_Path_Filename_Version").IsUnique();

            builder.Property(p => p.Path).HasColumnType("VARCHAR2").HasMaxLength(500).IsRequired();
            builder.Property(p => p.Filename).HasColumnType("VARCHAR2").HasMaxLength(100).IsRequired();
            builder.Property(p => p.Base64File).HasColumnType("CLOB").IsRequired();
            builder.Property(p => p.VersionIndex).IsRequired();
            builder.Property(p => p.IsLatestVersion).IsRequired();
            builder.Property(p => p.VersionFile).HasColumnType("VARCHAR2").HasMaxLength(20);
            builder.Property(p => p.CreatedAt).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.UpdatedAt).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
        }
    }
}
