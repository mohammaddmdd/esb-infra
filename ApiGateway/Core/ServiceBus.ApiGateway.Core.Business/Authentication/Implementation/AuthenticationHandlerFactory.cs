using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Infra.Log;
using ServiceBus.ApiGateway.Infra.MediatorWatcher;
using ServiceBus.ApiGateway.Core.Infra.Log;

namespace ServiceBus.ApiGateway.Core.Business.Authentication.Implementation
{
    public class AuthenticationHandlerFactory : IAuthenticationHandlerFactory
    {
        private readonly ILogger<AuthenticationHandlerFactory> _logger;

        public AuthenticationHandlerFactory(
            ILogger<AuthenticationHandlerFactory> logger
        )
        {
            _logger = logger;
        }
        public IAuthenticationMediator CreateHandler(string authenticationScheme, LogState? logState)
        {
            var mediator = MediatorManagerService.GetMediator<IAuthenticationMediator>(authenticationScheme, logState: logState).Result;
            if (mediator != null)
                return mediator;

            _logger.LogError($"AuthenticationHandlerNotFoundFor: {authenticationScheme}");
            throw new MediatorException($"Authentication Mediator: {authenticationScheme} Not Found", 800);
        }
    }
}
