using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Infra.Authentication;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mediator.Authentication.NoAuth
{
    public class Mediator : IAuthenticationMediator
    {
        public async Task<AuthenticateResult> AuthenticateAsync(RequestContext requestContext, IRequestManager requestManager, ILogger logger)
        {
            var apiKey = requestContext.Request.Headers.GetValue("ApiKey").ToSafeString();
            if (string.IsNullOrWhiteSpace(apiKey))
                apiKey = requestContext.Request.Headers.GetValue("x-api-key").ToSafeString();

            //for ClientInfo Auth
            //apiKey = "a8b40f20-da83-45ee-bf46-c1e4a9c717bf";
            var client = await requestManager.GetClientByApiKeyAsync(apiKey);
			var claims = new List<Claim>
            {
                new Claim(Constants.Claims.ApiKey, apiKey),
                new Claim(Constants.Claims.CustomerId, client.CustomerId.ToString(), ClaimValueTypes.Integer32),
                new Claim(Constants.Claims.ClientId, client.Id.ToString(), ClaimValueTypes.Integer32)
            };
            var principal = new ClaimPrincipal(new ClaimIdentity(claims));
            var ticket = new AuthenticationTicket(principal, Constants.Authentication.NoAuth);
            return AuthenticateResult.Success(ticket, client);
        }
    }
}
