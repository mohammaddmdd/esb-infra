using Microsoft.EntityFrameworkCore;
using UpdateAppSettings.Models;

namespace UpdateAppSettings
{

    public class EsbDbContext: DbContext
    {
        public DbSet<AppSetting> AppSettings { get; set; }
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
