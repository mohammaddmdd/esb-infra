using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Infra.Authentication;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Authentication;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Authentication.HttpBasicAuthenticationVer02
{
    public class Mediator : IAuthenticationMediator
    {
        public async Task<AuthenticateResult> AuthenticateAsync(RequestContext requestContext, IRequestManager requestManager, ILogger logger)
        {
            try
            {
                var authHeader = requestContext.Request.Headers["Authorization"].FirstOrDefault();

                if (authHeader != null && authHeader.StartsWith("Basic"))
                {
                    var encodedUsernamePassword = authHeader.Substring("Basic ".Length).Trim();
                    var usernamePassword = Encoding.UTF8.GetString(Convert.FromBase64String(encodedUsernamePassword));
                    var splitedValues = usernamePassword.Split(':');
                    var username = splitedValues[0];
                    var password = splitedValues[1];

                    var client = await requestManager.GetBasicAuthClient(username);
                    if (client == null || !(client.Enabled == true && client.EnabledCustomer == true))
                        return null;

                    logger.LogInformation($"ClientInfo- Id: {client.Id}- BasicAuthPassword: {client.BasicAuthPassword}");

                    //requestContext.Request.Headers.Add("ApiKey", client.ApiKey);
                    AddHeader(requestContext, "ApiKey", client.ApiKey);

                    logger.LogInformation($"EnableSHA1OnPassword:{SystemSettings.RequestManagerOptions.EnableSHA1OnPassword}");
                    if (SystemSettings.RequestManagerOptions.EnableSHA1OnPassword)
                    {
                        password = Cryptography.ToSHA1(password);
                        logger.LogInformation($"SHA1:{password}");
                    }

                    if (password != client.BasicAuthPassword) throw new AuthenticationException();//todo ask @tl => 500 internal server error   ServiceBusClientException.AuthenticationFailed;

                    var claims = new List<Claim>
                    {
                        new Claim(Constants.Claims.ApiKey, client.ApiKey),
                        new Claim(Constants.Claims.CustomerId, client.CustomerId.ToString(), ClaimValueTypes.Integer32),
                        new Claim(Constants.Claims.ClientId, client.Id.ToString(), ClaimValueTypes.Integer32)
                    };
                    var identity = new ClaimIdentity(claims);
                    var ticket = new AuthenticationTicket(new ClaimPrincipal(identity), Constants.Authentication.HttpBasicAuthenticationVer02);
                    return AuthenticateResult.Success(ticket, client);
                }

                throw new AuthenticationException();
            }
            catch (AuthenticationException ex)
            {
                logger.LogWarning(ex, ex.Message);
                throw;
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, ex.Message);
                throw new AuthenticationException();
            }
        }
        private static void AddHeader(RequestContext requestContext, string headerKey, string headerValue)
        {
            if (!requestContext.Request.Headers.ContainsKey(headerKey))
                requestContext.Request.Headers.Add(headerKey, new string[] { headerValue });
            else
                requestContext.Request.Headers[headerKey] = new string[] { headerValue };
        }
    }
}
