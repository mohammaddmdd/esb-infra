using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using ServiceBus.ApiGateway.Core.Business.TokenCryptography;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Infra.Authentication;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Options;
using Mediator.Authentication.TaxPayerAuth.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business;
using System.Security.Authentication;
using System.Security.Cryptography;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using System.Text;
using System;

namespace Mediator.Authentication.TaxPayerAuth
{
    public class Mediator : IAuthenticationMediator
    {
        public async Task<AuthenticateResult> AuthenticateAsync(RequestContext requestContext, IRequestManager requestManager, ILogger logger)
        {
            var path = requestContext.Request.Path.Value;

            if(path.IndexOf("GetToken",StringComparison.OrdinalIgnoreCase) != -1)
            {
                logger.LogInformation("TaxPayerAuthenticate with HttpBasicAuthenticationVer02");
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
            else
            {
                logger.LogInformation("TaxPayerAuthenticate with TaxPayerAuth");
                var token = requestContext.Request.Headers.GetValue("token").FirstOrDefault();

                if (token.Contains("bearer", StringComparison.OrdinalIgnoreCase))
                    token = token.Replace("bearer", "", StringComparison.OrdinalIgnoreCase).Trim();

                var oAuthLog = string.IsNullOrEmpty(token) ? string.Empty : "*****";
                logger.LogDebug($"TaxPayerAuth started. Token:{oAuthLog}");

                if (token == null)
                    return AuthenticateResult.Fail("NoTaxPayerAuthHeader", TaxPayerAuthAuthenticationErrors.NoTaxPayerAuthHeader);

                var rsaPrivateKey = await requestManager.GetMediatorServiceOption("OAuthPrivateKey");
                using var cryptoPrivate = new RSACryptoServiceProvider();
                cryptoPrivate.FromXmlString(rsaPrivateKey);
                var privateParam = cryptoPrivate.ExportParameters(true);
                using var rsa = RSA.Create(2048);
                rsa.ImportParameters(privateParam);

                var rsaPublicKey = await requestManager.GetMediatorServiceOption("OauthPublicKey");
                using var cryptoPublic = new RSACryptoServiceProvider();
                cryptoPublic.FromXmlString(rsaPublicKey);
                var publicParam = cryptoPublic.ExportParameters(false);

                Dictionary<string, object> payload;
                try
                {
                    var tokenPayload = Jwt.DecryptByte(token, rsa, JweAlgorithm.RSA_OAEP_256, JweEncryption.A128CBC_HS256, publicParam);

                    logger.LogInformation($"payload:{tokenPayload.ConvertToString()}");
                    payload = tokenPayload.ConvertToString().JsonDeserialize<Dictionary<string, object>>();

                    if (payload.TryGetValue("exp", out var exp) && IsExpired(Convert.ToDouble(exp)))
                        return AuthenticateResult.Fail("TokenExpired", TaxPayerAuthAuthenticationErrors.TokenExpired(token));
                }
                catch (Exception ex)
                {
                    logger.LogError($"TaxPayerAuth TokenDecryptionFailed. Error:{ex.Message}", ex);
                    return AuthenticateResult.Fail("TokenDecryptionException", TaxPayerAuthAuthenticationErrors.TokenDecryptionException(token));
                }

                var client = await requestManager.GetClientBySsoIdAsync(payload.GetValue("azp").ToSafeString().Replace(@"\""", ""));

                var claims = new List<Claim>
                {
                    new Claim(Constants.Claims.ApiKey, client.ApiKey),
                    new Claim(Constants.Claims.CustomerId, client.CustomerId.ToString(), ClaimValueTypes.Integer32),
                    new Claim(Constants.Claims.ClientId, client.Id.ToString(), ClaimValueTypes.Integer32)
                };
                var identity = new ClaimIdentity(claims);
                requestContext.Items.Add("TokenPayload", payload);
                var ticket = new AuthenticationTicket(new ClaimPrincipal(identity), Constants.Authentication.OAuth2);
                return AuthenticateResult.Success(ticket, client);
            }
        }

        #region PrivateMethods

        private static bool IsExpired(double exp)
        {
            var dtDateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
            dtDateTime = dtDateTime.AddSeconds(exp).ToLocalTime();
            if (dtDateTime.CompareTo(DateTime.Now) < 0)
                return true;
            return false;
        }

        private static void AddHeader(RequestContext requestContext, string headerKey, string headerValue)
        {
            if (!requestContext.Request.Headers.ContainsKey(headerKey))
                requestContext.Request.Headers.Add(headerKey, new string[] { headerValue });
            else
                requestContext.Request.Headers[headerKey] = new string[] { headerValue };
        }

        #endregion
    }
}