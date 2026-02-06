using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConvertAppSettingFileToDB.Contexts
{
    internal class OracleContext : BaseContext
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            ModelCreate(modelBuilder);
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseOracle(Program.Configuration.GetValue<string>("OracleConnectionStrings"))
                .UseUpperCaseNamingConvention().UseLazyLoadingProxies(true);

        }

        public static void ModelCreate(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("DBO");

            modelBuilder.Entity<InfraAppSetting>().HasKey(p => p.Id).HasName("PK_dbo.InfraAppSettings");
            modelBuilder.Entity<InfraAppSetting>().Property(p => p.Path).HasMaxLength(2000).IsUnicode().IsRequired();
            modelBuilder.Entity<InfraAppSetting>().Property(p => p.Using_Version).IsRequired();
            modelBuilder.Entity<InfraAppSetting>().Property(p => p.Description).HasMaxLength(2000);
            modelBuilder.Entity<InfraAppSetting>().Property(p => p.Default_Value).HasColumnType("NCLOB");
            modelBuilder.Entity<InfraAppSetting>().Property(p => p.App_Name).HasMaxLength(500).IsUnicode().IsRequired();
            modelBuilder.Entity<InfraAppSetting>().Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6);
            modelBuilder.Entity<InfraAppSetting>().Property(p => p.Id).HasColumnType("NVARCHAR2").HasMaxLength(40).HasConversion(v => v.ToString().ToUpper(), v => Guid.Parse(v.ToUpper()));

            modelBuilder.Entity<InfraAppSetting>().HasIndex(m => new { m.Path, m.App_Name, m.Using_Version })
                   .HasDatabaseName("IX_Path_AppName_UsingVersion").IsUnique();

            //modelBuilder.Entity<InfraAppSetting>().HasMany(s => s.InfraAppSettingValues)
            //    .WithOne(c => c.InfraAppSetting).OnDelete(DeleteBehavior.Cascade)
            //    .HasForeignKey(s => s.InfraAppSettingId);

        }
    }
}
