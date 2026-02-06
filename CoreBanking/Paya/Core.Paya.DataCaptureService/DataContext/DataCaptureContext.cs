using Core.Paya.DataCaptureService.DataContext.Configurations;
using Core.Paya.DataCaptureService.DataContext.Entitys;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Core.Paya.DataCaptureService.DataContext
{
    public class DataCaptureContext : DbContext
    {
        // EntityFrameworkCore\Add-Migration <Migration_Name> -Context DataCaptureContext -O 'DataContext\Migrations'

        public DbSet<DataCaptureTest> DataCaptureTests { get; set; }

        public DataCaptureContext()
        {

        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
           var configuration = new ConfigurationBuilder()
               .AddJsonFile("appsettings.json")
               .Build();

            optionsBuilder
               .ConfigureWarnings(warnings => warnings.Ignore(CoreEventId.NavigationBaseIncludeIgnored))
               .UseOracle(configuration.GetConnectionString("OracleConnectionString"),
                               options => { options.CommandTimeout(2000000); options.MigrationsHistoryTable("A0DATACAPTUREMIGRATIONSHISTORY", "DBO"); }
                              )
               .UseUpperCaseNamingConvention();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("DBO");
            modelBuilder.ApplyConfiguration(new DataCaptureTestConfiguration());
        }
    }
}
