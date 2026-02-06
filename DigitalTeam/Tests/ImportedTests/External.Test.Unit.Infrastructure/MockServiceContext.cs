using Microsoft.Extensions.Configuration;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using System.IO;



namespace External.Test.Unit.Infrastructure
{
    public abstract class MockServiceContext : ServiceBusContext
    {

        public MockServiceContext(ICurrentUser currentUser, IConfigurationRoot configuration) : base(currentUser,
            configuration)
        {
        }


        public static ServiceBusContext Initialize()
        {
            var settingsDirectory = Directory.GetParent(Directory.GetCurrentDirectory()).Parent.Parent.Parent.ToSafeString()
                                    + @"\ServiceBus.ApiGateway.NewWebApi\appsettings.json";
            var configuration = new ConfigurationBuilder()
                .AddJsonFile(settingsDirectory)
                .Build();
            return new ServiceBusContext(new FakeCurrentUser(), configuration);
        }
    }
}
