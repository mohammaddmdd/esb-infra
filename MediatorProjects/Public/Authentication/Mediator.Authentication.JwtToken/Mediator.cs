using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using Microsoft.IdentityModel.Tokens;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Infra.Authentication;

namespace Mediator.Authentication.JwtToken
{
    public class Mediator : IAuthenticationMediator
    {
        public async Task<AuthenticateResult> AuthenticateAsync(RequestContext requestContext, IRequestManager requestManager, ILogger logger)
        {
            try
            {
                string requestToken = null;
                string authorization = requestContext.Request.Headers.GetValue("Authorization").FirstOrDefault();
                string authorizationLog = string.IsNullOrEmpty(authorization) ? ""
                    : authorization.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase) ? "Bearer ******" : "******";
                logger.LogDebug($"JwtAuthHandler started. auth:{authorizationLog}");
                if (!string.IsNullOrEmpty(authorization) && authorization.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                    requestToken = authorization.Substring("Bearer ".Length).Trim();

                if (string.IsNullOrEmpty(requestToken))
                    return AuthenticateResult.Fail("NoAuthorizationHeader",
                        JwtAuthenticationErrors.NoAuthorizationHeader);

                var handler = new JwtSecurityTokenHandler();

                JwtSecurityToken jtwToken = handler.ReadToken(requestToken) as JwtSecurityToken;

                if (jtwToken?.SignatureAlgorithm != SecurityAlgorithms.RsaSha256)
                    return AuthenticateResult.Fail("InvalidSignatureAlgorithm",
                        JwtAuthenticationErrors.InvalidSignatureAlgorithm);

                if (!jtwToken.Payload.TryGetValue(Constants.Claims.ApiKey, out var apiKey))
                    return AuthenticateResult.Fail("NoApikeyInToken",
                        JwtAuthenticationErrors.NoApikeyInToken);

                logger.LogDebug($"ApiKey:{apiKey}, RequestToken: ******");
                ClientModel client = await requestManager.GetClientByApiKeyAsync(apiKey.ToString());

                RSAParameters rsaParameters;
                using (RSACryptoServiceProvider rsaCryptoServiceProvider = new RSACryptoServiceProvider())
                {
                    rsaCryptoServiceProvider.FromXmlString(client.PublicKey);
                    rsaParameters = rsaCryptoServiceProvider.ExportParameters(false);
                }

                TokenValidationParameters tokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    IssuerSigningKey = new RsaSecurityKey(rsaParameters)
                };

                var claimsPrincipal = handler.ValidateToken(requestToken, tokenValidationParameters, out SecurityToken securityToken);

                if (claimsPrincipal?.Identity?.IsAuthenticated != true)
                    return AuthenticateResult.Fail("InvalidToken", JwtAuthenticationErrors.InvalidToken);

                List<Claim> claims = new List<Claim>
                {
                    new Claim(Constants.Claims.ApiKey, apiKey.ToString()),
                    new Claim(Constants.Claims.CustomerId, client.CustomerId.ToString(), ClaimValueTypes.Integer32),
                    new Claim(Constants.Claims.ClientId, client.Id.ToString(), ClaimValueTypes.Integer32)
                };


                AuthenticationProperties authenticationProperties = new AuthenticationProperties
                {
                    AllowRefresh = false,
                    IssuedUtc = jtwToken.ValidFrom.ToUniversalTime(),
                    ExpiresUtc = jtwToken.ValidTo.ToUniversalTime()
                };
                var principal = new ClaimPrincipal(new ClaimIdentity(claims));
                var ticket = new AuthenticationTicket(principal, authenticationProperties, Constants.Authentication.JwtToken);
                return AuthenticateResult.Success(ticket, client);
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "JWTAuthenticationError");
               return AuthenticateResult.Fail(ex);
            }
        }
    }
}
