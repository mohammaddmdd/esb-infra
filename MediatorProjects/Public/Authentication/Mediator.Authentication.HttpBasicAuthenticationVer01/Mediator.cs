using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Infra.Authentication;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Authentication.HttpBasicAuthenticationVer01
{
    public class Mediator : IAuthenticationMediator
    {
        public async Task<AuthenticateResult> AuthenticateAsync(RequestContext requestContext, IRequestManager requestManager, ILogger logger)
        {
            try
            {
                string authHeader = requestContext.Request.Headers["Authorization"];

                if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Basic"))
                {
                    string encodedUsernamePassword = authHeader.Substring("Basic ".Length).Trim();
                    string usernamePassword = Encoding.UTF8.GetString(Convert.FromBase64String(encodedUsernamePassword));
                    var splitedValues = usernamePassword.Split(':');
                    var username = splitedValues[0];
                    var password = splitedValues[1];
                    var client = await requestManager.GetBasicAuthClient(username);
                    if (client == null || !(client.Enabled == true && client.EnabledCustomer == true))
                        return AuthenticateResult.Fail("ClientEmpty", new AuthenticationProperties(new Dictionary<string, string>() { { "", "" }, }));

                    requestContext.Request.Headers.Add("ApiKey", client.ApiKey);

                    var splittedPassword = password.SplitString(",");
                    var unixTimestamp = splittedPassword[1];
                    var hashUnixTimestamp = splittedPassword[2];

                    if (unixTimestamp.ToHMAC_SHA256(client.SharedSecret) == hashUnixTimestamp)
                    {
                        var claims = new List<Claim> {
                        new Claim(Constants.Claims.ApiKey, client.ApiKey),
                        new Claim(Constants.Claims.CustomerId, client.CustomerId.ToString(), ClaimValueTypes.Integer32),
                        new Claim(Constants.Claims.ClientId, client.Id.ToString(), ClaimValueTypes.Integer32)
                            };
                        var identity = new ClaimIdentity(claims);
                        var ticket = new AuthenticationTicket(new ClaimPrincipal(identity), Constants.Authentication.HttpBasicAuthenticationVer01);
                        return AuthenticateResult.Success(ticket, client);
                    }
                    logger.LogWarning($"HMAC Not Similar");
                    return AuthenticateResult.Fail("AuthFailed");
                }
                else
                    throw new Exception("Authorization Header Empty");
            }
            catch (MediatorException ex)
            {
                logger.LogError(ex, ex.Message);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}
