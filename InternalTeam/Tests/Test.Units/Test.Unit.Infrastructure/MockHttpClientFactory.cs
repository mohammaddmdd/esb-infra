using ServiceBus.ApiGateway.Business;
using ServiceBus.ApiGateway.Core.Business;

namespace Test.Unit.Infrastructure
{
    public class MockHttpClientFactory : HttpClientFactory
    {
        private static DispatcherOptions option;

        public MockHttpClientFactory() : base(option)
        {
        }
    }

}
