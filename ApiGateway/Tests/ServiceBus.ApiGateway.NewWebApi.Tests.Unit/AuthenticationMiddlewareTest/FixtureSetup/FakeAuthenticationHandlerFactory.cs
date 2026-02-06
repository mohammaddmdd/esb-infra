using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Moq;
using ServiceBus.ApiGateway.Core.Business.Authentication.Implementation;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace ServiceBus.ApiGateway.NewWebApi.Tests.Unit.AuthenticationMiddlewareTest.FixtureSetup
{
    internal class FakeAuthenticationHandlerFactory : AuthenticationHandlerFactory 
    {
        public IAuthenticationMediator mediator { get; set; }

        public FakeAuthenticationHandlerFactory(IMemoryCache memoryCache, ILogger<AuthenticationHandlerFactory> logger)
            : base(memoryCache, logger) { }

        public static FakeAuthenticationHandlerFactory Create()
        {
            var logger = new Mock<ILogger<AuthenticationHandlerFactory>>().Object;
            var memoryCache = new Mock<IMemoryCache>().Object;

            return new FakeAuthenticationHandlerFactory(memoryCache, logger);
        }

        protected override T GetMediator<T>(string mediatorName)
        {
            return (T) mediator;
        }
    }
}
