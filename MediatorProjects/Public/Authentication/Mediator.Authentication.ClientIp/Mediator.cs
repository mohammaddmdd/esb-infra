using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Infra.Authentication;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mediator.Authentication.ClientIp
{
    public class Mediator : IAuthenticationMediator
    {
        public async Task<AuthenticateResult> AuthenticateAsync(RequestContext requestContext, IRequestManager requestManager, ILogger logger)
        {
            var reqRes = GetRequestResponse(requestContext);

            var client = await requestManager.GetClientByIpAsync(reqRes.RequestSenderIp);
			var claims = new List<Claim>
            {
                new Claim(Constants.Claims.ApiKey, client.ApiKey),
                new Claim(Constants.Claims.CustomerId, client.CustomerId.ToString(), ClaimValueTypes.Integer32),
                new Claim(Constants.Claims.ClientId, client.Id.ToString(), ClaimValueTypes.Integer32)
            };

            var identity = new ClaimIdentity(claims);
            var ticket = new AuthenticationTicket(new ClaimPrincipal(identity), Constants.Authentication.ClientIp);
            return AuthenticateResult.Success(ticket, client);
        }

        private RequestResponseModel GetRequestResponse(RequestContext context)
        {
            return (RequestResponseModel)context.RequestResponse;
        }
    }
}
