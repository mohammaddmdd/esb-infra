using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace ServiceBus.Dashboard.Infra.UserManagement
{
    internal class SqlUserManagementDesignTimeFactory : IDesignTimeDbContextFactory<UserManagementContext>
    {
        public UserManagementContext CreateDbContext(string[] args)
        {
            var configuration = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", false, false)
                .Build();

            return new UserManagementContext(configuration.GetConnectionString("UserManagement"));
        }
    }
}
