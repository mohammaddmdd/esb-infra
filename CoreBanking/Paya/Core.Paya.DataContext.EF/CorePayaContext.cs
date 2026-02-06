using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;

namespace Core.Paya.DataContext.EF
{
    public class CorePayaContext : DbContext
    {

        public CorePayaContext()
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
                               options => { options.CommandTimeout(2000000); options.MigrationsHistoryTable("A0COREPAYAMIGRATIONSHISTORY", "DBO"); }
                              )
               .UseUpperCaseNamingConvention();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("DBO");

        }
    }
}
