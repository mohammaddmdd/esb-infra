using FakeItEasy;
using Microsoft.Extensions.Logging;
using Moq;
using ServiceBus.ApiGateway.Core.Business.Authentication;
using ServiceBus.ApiGateway.Core.Business.Authentication.Implementation;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Infra.Authentication;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using ServiceBus.ApiGateway.NewWebApi.Middleware;
using ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure;
using ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure.Fixtures.Shared;
using ServiceBus.ApiGateway.NewWebApi.Tests.Unit.AuthenticationMiddlewareTest.FixtureSetup;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.NewWebApi.Tests.Unit.AuthenticationMiddlewareTest
{
    internal class AuthenticationMiddlewareWarpper
    {
        private ILogger<AuthenticationMiddleware> _logger;
        private AuthenticationMiddleware _sut;
        
        public RequestContextBuilder RequestContextBuilder { get; private set; } 
        public RequestContext RequestContext { get; private set; } 
        public EsbRequestDelegate Delegate { get; set; }
        public IRequestManager RequestManager { get; set; } 

        internal AuthenticationMiddlewareWarpper(string senderIp = "")
        {
            Init();
            var moduleApiModel = new ModuleApiModelBuilder().Build();
            var module = new ModuleModelBuilder().WithRequestModuleApi(moduleApiModel).Build();
            var ip = string.IsNullOrWhiteSpace(senderIp) ? ValidValues.Ip2 : senderIp;
            var requestResponseBuilder = new RequestResponseModelBuilder().WithModule(module).WithRequestSenderIp(ip);
            RequestContextBuilder = new RequestContextBuilder(requestResponseBuilder);
        }
        
        internal AuthenticationMiddlewareWarpper(RequestResponseModel requestResponse)
        {
            Init();
            RequestContextBuilder = new RequestContextBuilder().WithRequestResponseModel(requestResponse);
        }
        
        private void Init()
        {
            _logger = new Mock<ILogger<AuthenticationMiddleware>>().Object; 
            Delegate = new EsbRequestDelegate((innerContext) => Task.CompletedTask);
            
            RequestManager = A.Fake<IRequestManager>();
            A.CallTo(() => RequestManager
                            .GetClientByApiKeyAsync(A<string>.That.Not.IsNullOrEmpty()))
                            .Returns(Task.FromResult(new ClientModel()));
        }

        private IAuthenticationHandlerFactory InitAuthenticationHandlerFactory()
        {
            var authenticationMediator = new Mock<IAuthenticationMediator>();
            authenticationMediator.Setup(mediator => mediator
                                            .AuthenticateAsync(It.IsAny<RequestContext>(), It.IsAny<IRequestManager>(), It.IsAny<ILogger>()))
                                            .ReturnsAsync(new AuthenticateResultBuilder().BuildSuccess());

            var factory = FakeAuthenticationHandlerFactory.Create();
            factory.mediator = authenticationMediator.Object;
            return factory;
        }

        public async Task Invoke(IAuthenticationHandlerFactory handlerFactory = null)
        {
            RequestContext = RequestContextBuilder.BuildDefult();
            var factory = handlerFactory ?? InitAuthenticationHandlerFactory();
            _sut = new AuthenticationMiddleware(Delegate, _logger);
            await _sut.Invoke(RequestContext, RequestManager, factory);
        }

    }
}
