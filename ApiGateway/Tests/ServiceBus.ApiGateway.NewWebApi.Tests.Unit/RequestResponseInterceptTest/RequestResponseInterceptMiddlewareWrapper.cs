using FakeItEasy;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess;
using ServiceBus.ApiGateway.NewWebApi.Middleware;
using ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using Moq;
using Microsoft.Extensions.Logging;

namespace ServiceBus.ApiGateway.NewWebApi.Tests.Unit.RequestResponseInterceptTest
{
    internal class RequestResponseInterceptMiddlewareWrapper
    {
        private RequestContextBuilder _requestContextBuilder;
        private RequestContext _requestContext;
        private IIncrementThrottleHandler _incrementThrottleHandler;
        private IRequestResponseSettingHandler _requestResponseSettingHandler;
        private IRequestManager _requestManager;
        private RequestResponseInterceptMiddleware _sut;


        internal RequestResponseInterceptMiddlewareWrapper(RequestResponseModel requestResponse)
        {
            _requestResponseSettingHandler = A.Fake<IRequestResponseSettingHandler>();
            _incrementThrottleHandler = A.Fake<IIncrementThrottleHandler>();
            _requestManager = A.Fake<IRequestManager>();
            _requestContextBuilder = new RequestContextBuilder();
            _requestContextBuilder.WithRequestResponseModel(requestResponse);

            var logger = new Mock<ILogger<RequestResponseInterceptMiddleware>>().Object;
            var requestDelegate = new EsbRequestDelegate((innerContext) => Task.FromResult(0));
            _sut = new RequestResponseInterceptMiddleware(requestDelegate, logger);
        }

        internal IRequestManager GetRequestManager()
        {
            return _requestManager;
        }
        
        internal IIncrementThrottleHandler GetIncrementThrottleHandler()
        {
            return _incrementThrottleHandler;
        }

        internal RequestResponseModel GetRequestResponse() 
        {
            return HelperMethods.GetRequestResponse(_requestContext);
        }

        internal RequestContext GetRequestContext()
        {
            return _requestContext;
        }

        internal async Task InvokeSut()
        {
            _requestContext = _requestContextBuilder.BuildDefult();
            await _sut.InvokeAsync(_requestContext, _incrementThrottleHandler, _requestResponseSettingHandler, _requestManager);
        }
    }
}
