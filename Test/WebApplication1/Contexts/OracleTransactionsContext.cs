
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore.Diagnostics;
using WebApplication1.Contexts.OracleConfiguration;

namespace WebApplication1.Contexts
{
    public class OracleTransactionsContext : DbContext
    {
        private readonly string _connectionString;

        public OracleTransactionsContext(string connectionString)
        {
            _connectionString = connectionString;
        }

        public OracleTransactionsContext() { }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            ModelCreate(modelBuilder);
        }
        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            Configure(_connectionString, options, null);
        }
        public static void Configure(string ConnectionString, DbContextOptionsBuilder DbContextOptionsBuilder, ILoggerFactory loggerFactory, int commandTimeout = 60)
        {
            DbContextOptionsBuilder
                .ConfigureWarnings(warnings => warnings.Ignore(CoreEventId.NavigationBaseIncludeIgnored))
                .UseOracle(ConnectionString,
                options => { options.CommandTimeout(commandTimeout); options.MigrationsHistoryTable("A0BTMMIGRATIONSHISTORY", "TRANSACTION"); }
                ).UseUpperCaseNamingConvention()
                 //.UseLoggerFactory(loggerFactory)
                 .UseLazyLoadingProxies(true);
        }

        public static void ModelCreate(ModelBuilder modelBuilder)
        {

            modelBuilder.HasDefaultSchema("TRANSACTION");
            modelBuilder.ApplyConfiguration(new PayaPaymentOrderConfiguration());
            modelBuilder.ApplyConfiguration(new PayaPaymentOrderDetailsConfiguration());
        }
    }

    public class OracleDesignTimeContextFactory : IDesignTimeDbContextFactory<OracleTransactionsContext>
    {
        public OracleTransactionsContext CreateDbContext(string[] args)
        {
            var configuration = new ConfigurationBuilder()
                           .AddJsonFile("appsettings.json")
                           .Build();
            configuration.GetSection("DbType").Value = "Oracle";
            return new OracleTransactionsContext(configuration.GetConnectionString("OracleWriteConnection"));

        }
    }

}