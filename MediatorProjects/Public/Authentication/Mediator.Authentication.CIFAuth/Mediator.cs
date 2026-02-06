using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Linq;
using ServiceBus.ApiGateway.Core.Infra.Authentication;

namespace Mediator.Authentication.CIFAuth
{
    public class Mediator : IAuthenticationMediator
    {
        public async Task<AuthenticateResult> AuthenticateAsync(RequestContext requestContext, IRequestManager requestManager, ILogger logger)
        {
            var requestBodyBytes = requestContext.Request.Body;
            var soapAction = requestManager.FillSoapActionHeaderIfEmpty(requestContext, requestBodyBytes);
            soapAction = soapAction.Replace("\"", "");

            if (soapAction.Split('/').Last().ToLowerInvariant() == "loginrequest" || soapAction.Split('/').Last().ToLowerInvariant() == "login")
            {
                try
                {
                    string nickname, password;
                    using (var stream = new MemoryStream(requestBodyBytes))
                    {
                        var element = XElement.Load(stream);
                        nickname = element.Descendants().Single(n => n.Name == "arg0").Value;
                        password = element.Descendants().Single(n => n.Name == "arg1").Value;
                    }

                    if (string.IsNullOrWhiteSpace(nickname) || string.IsNullOrWhiteSpace(password))
                        throw SepahGateException.InputParametersGateException("پارامترهای ورودی نا معتبر می باشند",
                            "XML_PARSE_ERROR");// @tl 400 bad request

                    logger.LogDebug($"CIFAuthHandler started. Nickname:{nickname}");

                    var client = await requestManager.GetCIFClientByNicknameAndPasswordAsync(nickname, password);
					requestContext.Request.Headers.TryAdd("ApiKey", client.ApiKey);
                    var apiKey = requestContext.Request.Headers.GetValue("ApiKey").FirstOrDefault();
                    var claims = new List<Claim>
                    {
                        new Claim(Constants.Claims.ApiKey, apiKey),
                        new Claim(Constants.Claims.CustomerId, client.CustomerId.ToString(), ClaimValueTypes.Integer32),
                        new Claim(Constants.Claims.ClientId, client.Id.ToString(), ClaimValueTypes.Integer32)
                    };
                    var identity = new ClaimIdentity(claims);
                    var ticket = new AuthenticationTicket(new ClaimPrincipal(identity), Constants.Authentication.CIFAuth);
                    return AuthenticateResult.Success(ticket, client);
                }
                catch (SepahGateException ex)
                {
                    throw;
                }
                catch (Exception e)
                {
                    throw SepahGateException.InputParametersGateException("پارامترهای ورودی نا معتبر می باشند", "XML_PARSE_ERROR");
				}
            }

            try
            {
                string sessionId;
                using (var stream = new MemoryStream(requestBodyBytes))
                {
                    var element = XElement.Load(stream);
                    sessionId = element.Descendants().Single(n => n.Name == "arg0").Value;
                }

                var client = await requestManager.GetCIFSession(sessionId);
                if (client == null)
                {
                    throw SepahGateException.NotLoggedinException("لاگین به درگاه صورت نگرفته است", "NOT_LOGIN_ERROR");
				}

                var claims = new List<Claim>
                {
                    new Claim(Constants.Claims.ApiKey, client.ApiKey),
                    new Claim(Constants.Claims.CustomerId, client.CustomerId.ToString(), ClaimValueTypes.Integer32),
                    new Claim(Constants.Claims.ClientId, client.Id.ToString(), ClaimValueTypes.Integer32)
                };
                var identity = new ClaimIdentity(claims);
                var ticket = new AuthenticationTicket(new ClaimPrincipal(identity), Constants.Authentication.CIFAuth);
                return AuthenticateResult.Success(ticket, client);
            }
			catch (SepahGateException ex)
			{
				throw;
			}
			catch (Exception e)
            {
                throw SepahGateException.NotLoggedinException("لاگین به درگاه صورت نگرفته است", "NOT_LOGIN_ERROR");
			}
        }
    }
}
