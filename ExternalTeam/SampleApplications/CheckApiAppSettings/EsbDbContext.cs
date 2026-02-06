using CheckApiAppSettings.Models;
using Microsoft.EntityFrameworkCore;

namespace CheckApiAppSettings
{
    public class EsbDbContext : DbContext
    {
        public DbSet<ModuleApiStep> ModuleApiSteps { get; set; }
        public DbSet<AppSetting> AppSettings{ get; set; }
        public DbSet<ModuleApiAppSetting> ModuleApiAppSettings { get; set; }

        private readonly string _connectionString;

        public EsbDbContext(string connectionString)
        {
            _connectionString = connectionString;
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(_connectionString);
            base.OnConfiguring(optionsBuilder);
        }
    }
}
