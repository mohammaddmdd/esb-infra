using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace ServiceBus.Dashboard.Infra.UserManagement
{
    internal class OracleUserManagementDesignTimeFactory : IDesignTimeDbContextFactory<OracleUserManagementContext>
    {
        public OracleUserManagementContext CreateDbContext(string[] args)
        {
            var configuration = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", false, false)
                .Build();

            return new OracleUserManagementContext(configuration.GetConnectionString("OracleConnectionString"));
        }
    }
}
