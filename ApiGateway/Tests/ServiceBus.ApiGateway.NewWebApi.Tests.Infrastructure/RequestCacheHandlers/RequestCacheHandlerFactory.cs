using Microsoft.Extensions.Logging;
using Moq;
using ServiceBus.ApiGateway.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure;

namespace ServiceBus.ApiGateway.NewWebApi.Tests.FixtureSetup.RequestCacheHandlers
{
    public partial class RequestCacheHandlerFactory
    {
        public static IRequestCacheHandler Create(BaseContext context)
        {
            var requestManager = new RequestManagerBuilder().WithBaseContext(context).Build();
            var logger = new Mock<ILogger<RequestCacheHandler>>().Object;
            return new MockRequestCacheHandler(requestManager, logger);
        }
    }
}
