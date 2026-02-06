using InsertConfig.Models;
using Microsoft.EntityFrameworkCore;

namespace InsertConfig
{
    public class EsbDbContext : DbContext
    {
        public DbSet<Mediator> Mediators { get; set; }
        public DbSet<ModuleApiStep> ModuleApiSteps { get; set; }
        public DbSet<AppSetting> AppSettings { get; set; }
        public DbSet<ModuleApiAppSetting> ModuleApiAppSettings { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=10.100.8.238;Initial Catalog=TestEsbEndVersion2;User ID=AppUser;Password=123;TrustServerCertificate=True;");
            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}
