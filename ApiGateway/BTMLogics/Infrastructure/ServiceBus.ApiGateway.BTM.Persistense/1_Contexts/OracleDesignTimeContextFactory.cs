using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts
{
    class OracleDesignTimeContextFactory : IDesignTimeDbContextFactory<OracleTransactionsContext>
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
