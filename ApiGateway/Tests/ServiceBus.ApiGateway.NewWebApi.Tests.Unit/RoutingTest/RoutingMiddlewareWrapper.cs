using FakeItEasy;
using Infrastructures.CircuitBreaker;
using Infrastructures.CircuitBreaker.Infra.Configs;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Business.MessageQueue;
using ServiceBus.ApiGateway.Business.MessageQueue.CircuiteBreakerProtection.Sterategies;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using ServiceBus.ApiGateway.NewWebApi.Middleware;
using ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.NewWebApi.Tests.Unit.RoutingTest
{
    internal class RoutingMiddlewareWrapper
    {
        private ILogger<RoutingMiddleware> _logger = A.Fake<ILogger<RoutingMiddleware>>();
        public RequestContext RequestContext { get; set; }
        public RequestResponseModel RequestResponse { get; set; }
        private readonly IRequestManager _requestManager;
        private RoutingMiddleware _sut;

        public RequestContextBuilder RequestContextBuilder = new RequestContextBuilder();
        public RequestResponseModelBuilder RequestResponseModelBuilder = new RequestResponseModelBuilder();

        internal RoutingMiddlewareWrapper(RequestContext requestContext, IRequestManager requestManager, EsbRequestDelegate @delegate = null)
        {
            var requestDelegate = @delegate ?? new EsbRequestDelegate((innerContext) => Task.CompletedTask);
            CreateSut(requestDelegate);
            RequestContext = requestContext;
            _requestManager = requestManager;
        }

        internal RoutingMiddlewareWrapper(IRequestManager requestManager, EsbRequestDelegate @delegate = null)
        {
            var requestDelegate = @delegate ?? new EsbRequestDelegate((innerContext) => Task.CompletedTask);
            CreateSut(requestDelegate);
            _requestManager = requestManager;
        }

        internal async Task InvokeSutAsync()
        {
            RequestResponse = RequestResponseModelBuilder.Build();
            RequestContext = RequestContextBuilder.WithRequestResponseModel(RequestResponse).BuildDefult();
            await _sut.InvokeAsync(RequestContext, _requestManager);
        }

        private void CreateSut(EsbRequestDelegate requestDelegate)
        {
            _sut = new RoutingMiddleware(requestDelegate, A.Fake<IApiCircuitBreakerProtectorFactory>());
        }
    }
}
