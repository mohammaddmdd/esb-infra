
using WebApplication1.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using WebApplication1.Contexts.OracleConfiguration;

namespace WebApplication1.Contexts
{
    public class TransactionsContext : DbContext
    {
        protected string _cConnectionString;
        protected static string defaultConnectionString;
        protected readonly IConfigurationRoot _configuration;
        protected readonly ILoggerFactory _loggerFactory;

        public TransactionsContext(string cConnectionString, IConfigurationRoot configuration, ILoggerFactory loggerFactory)
        {
            _cConnectionString = cConnectionString;
            _configuration = configuration;
            _loggerFactory = loggerFactory;
        }

        //---- todo: temp - for btm
        public TransactionsContext()
        {
            _cConnectionString = defaultConnectionString;
            _configuration = new ConfigurationBuilder()
                           .AddJsonFile("appsettings.json")
                           .Build();
        }

        public TransactionsContext(string cConnectionString, ILoggerFactory loggerFactory)
        {
            _cConnectionString = cConnectionString;
            _configuration = new ConfigurationBuilder()
                            .AddJsonFile("appsettings.json")
                            .Build();
            _loggerFactory = loggerFactory;
        }

        public static void SetConnectionString(string cConnectionString)
        {
            if (string.IsNullOrEmpty(cConnectionString))
                throw new ArgumentNullException("ConnectionString can't be null");

            defaultConnectionString = cConnectionString;
        }

        public DbSet<PayaPaymentOrder> PayaPaymentOrder { get; set; }
        public DbSet<PayaPaymentOrderDetails> PayaPaymentOrderDetails { get; set; }
        
        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            string dbType = _configuration.GetSection("DbType").Value?.ToUpper();
            if (string.IsNullOrEmpty(dbType))
                dbType = _configuration.GetSection("ConnectionStrings:DbType").Value?.ToUpper();

            switch (dbType)
            {
                case "ORACLE":
                    {
                        var commandTimeout = _configuration.GetValue<int>("CommandTimeout");
                        OracleTransactionsContext.Configure(_cConnectionString, options, _loggerFactory, commandTimeout);
                        break;
                    }
                case "SQL":
                    {
                        ConfigureContext(_cConnectionString, options);
                        break;
                    }
                default:
                    throw new ApplicationException("Invalid DbType in Appsettings");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("TRANSACTION");
            string dbType = _configuration.GetSection("DbType").Value?.ToUpper();
            if (string.IsNullOrEmpty(dbType))
                dbType = _configuration.GetSection("ConnectionStrings:DbType").Value?.ToUpper();

            switch (dbType)
            {
                case "ORACLE":
                    {
                        OracleTransactionsContext.ModelCreate(modelBuilder);
                        break;
                    }
                case "SQL":
                    {
                        CreateModel(modelBuilder);
                        break;
                    }
                default:
                    throw new ApplicationException("Invalid DbType in Appsettings");
            }

        }

        public static void ConfigureContext(string connectionString, DbContextOptionsBuilder options)
        {
            options
                .ConfigureWarnings(warnings => warnings.Ignore(CoreEventId.NavigationBaseIncludeIgnored))
                .UseSqlServer(connectionString, x =>
            {
                x.MigrationsHistoryTable("A0BtmMigrationsHistory", "dbo");
            }).UseLazyLoadingProxies(true);
        }

        public static void CreateModel(ModelBuilder modelBuilder)
        {
           
            modelBuilder.HasDefaultSchema("Transaction");
            modelBuilder.ApplyConfiguration(new PayaPaymentOrderConfiguration());
            modelBuilder.ApplyConfiguration(new PayaPaymentOrderDetailsConfiguration());
        }

       
    }
}