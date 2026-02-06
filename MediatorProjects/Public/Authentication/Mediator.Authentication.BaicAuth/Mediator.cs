using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Infra.Authentication;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.Authentication.BaicAuth
{
    public class Mediator : IAuthenticationMediator
    {
        public async Task<AuthenticateResult> AuthenticateAsync(RequestContext requestContext, IRequestManager requestManager, ILogger logger)
        {
            var requestBodyBytes = requestContext.Request.Body;
            var client = await ClientModel.CreateAsyncBaseAuth(requestManager, requestBodyBytes, new[] { "arg0", "clientInfo" }); 
            if (string.IsNullOrWhiteSpace(requestContext.Request.Headers.GetValue("ApiKey").FirstOrDefault()))
            {
                requestContext.Request.Headers.TryAdd("ApiKey", client.ApiKey);
            }
            var apiKey = requestContext.Request.Headers.GetValue("ApiKey").FirstOrDefault();
            var claims = new List<Claim>
            {
                new Claim(Constants.Claims.ApiKey, apiKey),
                new Claim(Constants.Claims.CustomerId, client.CustomerId.ToString(), ClaimValueTypes.Integer32),
                new Claim(Constants.Claims.ClientId, client.Id.ToString(), ClaimValueTypes.Integer32)
            };
            var identity = new ClaimIdentity(claims);
            var ticket = new AuthenticationTicket(new ClaimPrincipal(identity), Constants.Authentication.BasicAuth);
            return AuthenticateResult.Success(ticket, client);
        }
    }
}
