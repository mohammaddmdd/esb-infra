using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts
{
    class SqlDesignTimeContextFactory : IDesignTimeDbContextFactory<TransactionsContext>
    {
        public TransactionsContext CreateDbContext(string[] args)
        {
            var configuration = new ConfigurationBuilder()
                           .AddJsonFile("appsettings.json")
                           .Build();
            configuration.GetSection("DbType").Value = "Sql";
            return new TransactionsContext(configuration.GetConnectionString("WriteConnection"), null);
        }
    }
}
