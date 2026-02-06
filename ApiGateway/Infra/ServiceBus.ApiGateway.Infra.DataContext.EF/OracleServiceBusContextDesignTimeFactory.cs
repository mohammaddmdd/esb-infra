using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF
{
    internal class OracleServiceBusContextDesignTimeFactory : IDesignTimeDbContextFactory<OracleServiceBusContext>
    {
        public OracleServiceBusContext CreateDbContext(string[] args)
        {
            var configuration = new ConfigurationBuilder()
                            .AddJsonFile("appsettings.json", false, false)
                            .Build();
            var commandTimeout = configuration.GetSection("RequestManagerOptions").GetValue<int>("CommandTimeout");
            if (commandTimeout == 0)
                commandTimeout = 60;

            var customConfig = new CustomConfigurationRoot()
            {
                ConnectionString = configuration.GetConnectionString("OracleConnectionString"),
                DbType = "Oracle",
                HistoryOptions = null,
                CommandTimeout = commandTimeout
            };
            return new OracleServiceBusContext(new NoOpCurrentUser(), customConfig, null);
        }
    }
}
