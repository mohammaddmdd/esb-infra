using Microsoft.Extensions.Logging;
using Moq;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using ServiceBus.ApiGateway.Core.Infra.Uitlity.Core.Interfaces;
using ServiceBus.ApiGateway.NewWebApi.Middleware;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure;
using ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure.Fixtures.Shared;
using FakeItEasy;
using ServiceBus.ORMProvider.Interfaces;
using ServiceBus.ApiGateway.NewWebApi.Helper;

namespace ServiceBus.ApiGateway.NewWebApi.Tests.Unit.DiagnosticMiddlewareTest
{
    internal class DiagnosticMiddlewareWrapper
    {
        private readonly RequestManagerOptionsBuilder _requestManagerOptionsBuilder;
        private ILogger<DiagnosticMiddleware> _logger = A.Fake<ILogger<DiagnosticMiddleware>>();
        public IRequestManager RequestManager { get; } = A.Fake<IRequestManager>();
        private IClientIpUtil _clientIpUtil;
        private RequestContext _requestContext;
        private DiagnosticMiddleware _sut;

        internal DiagnosticMiddlewareWrapper(RequestContext requestContext, EsbRequestDelegate @delegate= null)
        {
            var requestDelegate = @delegate ?? new EsbRequestDelegate((innerContext) => Task.CompletedTask);
            _sut = new DiagnosticMiddleware(requestDelegate, _logger, A.Fake<IDataBaseEngineHandler>(), A.Fake<ValueAssigner>());

            _requestContext = requestContext;

            _requestManagerOptionsBuilder = new RequestManagerOptionsBuilder();
            SystemSettings.RequestManagerOptions = _requestManagerOptionsBuilder
                .WithForwardIpHeader("HTTP_X_FORWARDED_FOR")
                .WithEsbSymmetricKey(ValidValues.EsbSymmetricKey)
                .Build();

            SystemSettings.DispatcherOptions = new DispatcherOptions();
            SystemSettings.DispatcherOptions.CurrentZone = "Dmz";

           

            var clientIpUtil = new Mock<IClientIpUtil>();
            clientIpUtil.Setup(util => util.GetIp(_requestContext, SystemSettings.RequestManagerOptions.ForwardIpHeader)).Returns("testip");
            _clientIpUtil = clientIpUtil.Object;

        }

        internal async Task InvokeSut()
        {
            await _sut.InvokeAsync(_requestContext, _clientIpUtil, RequestManager);
        }
        
    }
}

