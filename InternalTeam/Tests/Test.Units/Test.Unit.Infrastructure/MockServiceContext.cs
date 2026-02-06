using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Infra.DataContext.EF;

namespace Test.Unit.Infrastructure
{
    public abstract class MockServiceContext : ServiceBusContext
    {
        protected MockServiceContext(ICurrentUser currentUser, CustomConfigurationRoot customConfig) : base(currentUser, customConfig)
        {
        }

        public static ServiceBusContext Initialize()
        {
            //var settingsDirectory = Directory.GetParent(Directory.GetCurrentDirectory()).Parent.Parent.Parent.ToSafeString()
            //                        + @"\ServiceBus.ApiGateway.NewWebApi\appsettings.json";
            //var configuration = new ConfigurationBuilder()
            //    .AddJsonFile(settingsDirectory)
            //    .Build();
            //return new ServiceBusContext(new FakeCurrentUser(), configuration);

            return new ServiceBusContext(new FakeCurrentUser(), new CustomConfigurationRoot());
        }
    }
}
