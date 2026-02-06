using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF
{
    internal class ServiceBusContextDesignTimeFactory : IDesignTimeDbContextFactory<ServiceBusContext>
    {
        public ServiceBusContext CreateDbContext(string[] args)
        {
            var configuration = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", false, false)
                .Build();


            var customConfig = new CustomConfigurationRoot()
            {
                ConnectionString = configuration.GetConnectionString("ServiceBusContext"),
                DbType = "Sql",
                HistoryOptions = null

            };
            return new ServiceBusContext(new NoOpCurrentUser(), customConfig);// configuration);
        }
    }
}
