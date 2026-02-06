using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess;
using ServiceBus.ApiGateway.NewWebApi.Middleware;
using ServiceBus.ApiGateway.NewWebApi.Tests.FixtureSetup.RequestCacheHandlers;
using ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure;
using ServiceBus.ApiGateway.NewWebApi.Tests.Unit.CacheMiddlewareTest.FixtureSetup;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using FakeItEasy;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace ServiceBus.ApiGateway.NewWebApi.Tests.Unit.CacheMiddlewareTest
{
    internal class CacheMiddlewareWrapper
    {
        private ILogger<CacheMiddleware> _logger = A.Fake<ILogger<CacheMiddleware>>();
        private CacheMiddleware _sut;
        private RequestContext _requestContext;
        private IRequestCacheHandler _requestCacheHandler;
        public EsbRequestDelegate Delegate { get; set; }

        public CacheMiddlewareWrapper(RequestResponseModel requestResponseModel, RequestManagerOptions requestManagerOptions = null)
        {
            SystemSettings.RequestManagerOptions = requestManagerOptions ?? new RequestManagerOptionsBuilder().Build();

            Delegate = new EsbRequestDelegate((innerContext) => Task.CompletedTask);
            
            _requestCacheHandler = RequestCacheHandlerFactory.Create(DbContextProviderProvider.CreateAndSetup());
            _requestContext = new RequestContextBuilder().WithRequestResponseModel(requestResponseModel).BuildDefult();
        }

        internal async Task Invoke()
        {
            _sut = new CacheMiddleware(Delegate, _logger);
            await _sut.Invoke(_requestContext, _requestCacheHandler);
        }

        internal RequestContext GetRequestContext()
        {
            return _requestContext;
        }
    }
}
