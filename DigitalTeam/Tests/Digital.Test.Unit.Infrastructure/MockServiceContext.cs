using Microsoft.Extensions.Configuration;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using System.IO;

namespace Digital.Test.Unit.Infrastructure
{
    public abstract class MockServiceContext : ServiceBusContext
    {

        public MockServiceContext(ICurrentUser currentUser, CustomConfigurationRoot customConfig) : base(currentUser,
            customConfig)
        {
        }


        public static ServiceBusContext Initialize()
        {
            var settingsDirectory = Directory.GetParent(Directory.GetCurrentDirectory()).Parent.Parent.Parent.ToSafeString()
                                    + @"\ServiceBus.ApiGateway.NewWebApi\appsettings.json";
            var configuration = (CustomConfigurationRoot)new ConfigurationBuilder()
                .AddJsonFile(settingsDirectory)
                .Build();
            return new ServiceBusContext(new FakeCurrentUser(), configuration);
        }
    }
}
