using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Infra.Log;

namespace ServiceBus.ApiGateway.Core.Business.Authentication
{
    public interface IAuthenticationHandlerFactory
    {
        IAuthenticationMediator CreateHandler(string authenticationScheme, LogState? logState);
    }
}
