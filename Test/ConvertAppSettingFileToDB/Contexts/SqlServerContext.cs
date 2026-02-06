using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;

namespace ConvertAppSettingFileToDB.Contexts
{
    public class SqlServerContext : BaseContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder
                .ConfigureWarnings(warnings => warnings.Ignore(CoreEventId.NavigationBaseIncludeIgnored))
                .UseSqlServer(Program.Configuration.GetValue<string>("SqlConnectionStrings"),
                x =>
                {
                    x.MigrationsHistoryTable("A0EsbMigrationsHistory", "dbo");
                });
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<InfraAppSetting>().HasKey(p => p.Id).HasName("PK_dbo.InfraAppSettings");
            modelBuilder.Entity<InfraAppSetting>().Property(p => p.Id).HasDefaultValueSql("NEWSEQUENTIALID()");
            modelBuilder.Entity<InfraAppSetting>().Property(p => p.Path).HasMaxLength(2000).IsUnicode().IsRequired();
            modelBuilder.Entity<InfraAppSetting>().Property(p => p.Description).HasMaxLength(2000);
            modelBuilder.Entity<InfraAppSetting>().Property(p => p.App_Name).HasMaxLength(500).IsRequired().IsUnicode();
            modelBuilder.Entity<InfraAppSetting>().Property(p => p.Using_Version);
            modelBuilder.Entity<InfraAppSetting>().Property(p => p.InsertDate).HasColumnType("datetime");

            modelBuilder.Entity<InfraAppSetting>().HasIndex(m => new { m.Path, m.App_Name, m.Using_Version })
                        .HasDatabaseName("IX_Path_AppName_UsingVersion").IsUnique();

            //modelBuilder.Entity<InfraAppSetting>().HasMany(s => s.InfraAppSettingValues)
            //    .WithOne(c => c.InfraAppSetting).OnDelete(DeleteBehavior.Cascade)
            //    .HasForeignKey(s => s.InfraAppSettingId);

        }
    }
}