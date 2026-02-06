using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Infra.Authentication;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Options;
using System.Web;

namespace Mediator.Authentication.DigitalSignature
{
    public class Mediator : IAuthenticationMediator
    {
        public async Task<AuthenticateResult> AuthenticateAsync(RequestContext requestContext, IRequestManager requestManager, ILogger logger)
        {
            try
            {
                string apiKey = requestContext.Request.Headers.GetValue("ApiKey").FirstOrDefault();
                string signature = requestContext.Request.Headers.GetValue("Signature").FirstOrDefault();
                string signatureLog = string.IsNullOrEmpty(signature) ? string.Empty : "******";

                logger.LogDebug($"SignAuthHandler started. apiKey: {apiKey}, sig: {signatureLog}");
                if (string.IsNullOrEmpty(signature))
                {
                    return AuthenticateResult.Fail("NoSignatureHeader",
                        SignatureAuthenticationErrors.NoSignatureHeader);
                }

                ClientModel client = await requestManager.GetClientByApiKeyAsync(apiKey);
               
                if (string.IsNullOrEmpty(client.PublicKey))
                {
                    return AuthenticateResult.Fail($"InvalidPublicKeyForClient {client.Id}",
                        SignatureAuthenticationErrors.InvalidPublicKey(client.Id));
                }

                bool isVerifiedSign = false;

				if (SystemSettings.RequestManagerOptions.ServicesWithBigFiles.Split(",")
                     .Select(a => a.ToLower()).Contains(requestContext.Request.Path.Value.ToLower().TrimStart('/')))
                    isVerifiedSign = true;

                else
                {
                    if (requestContext.Request.BigRequest)
                    {
                        if (!string.IsNullOrWhiteSpace(requestContext.Request.ContentType) &&
										requestContext.Request.ContentType.ToLower().Contains("multipart"))
						{
							try
							{
								var authenticator = new MultiPartLargeFileAuthenticator();
								await authenticator.Authenticate(requestContext, client, logger);
								isVerifiedSign = true;
							}
							catch (MediatorException ex)
							{
								logger.LogWarning(ex, ex.Message);
								isVerifiedSign = false;
							}
							catch (Exception ex)
							{
								logger.LogError(ex, ex.Message);
								isVerifiedSign = false;
							}
						}
						else if (!string.IsNullOrWhiteSpace(requestContext.Request?.ContentType) &&
										!requestContext.Request.ContentType.ToLower().Contains("urlencoded"))
						{
							try
							{
								var authenticator = new LargeFileAuthenticator();
								authenticator.Authenticate(requestContext, client, logger);
								isVerifiedSign = true;
							}
							catch (MediatorException ex)
							{
                                logger.LogWarning(ex, ex.Message);
								isVerifiedSign = false;
							}
							catch (Exception ex)
							{
								logger.LogError(ex, ex.Message);
								isVerifiedSign = false;
							}
						}

					}
                    else
                    {
                        var requestBodyBytes = requestContext.Request.Body;

                        if (!string.IsNullOrWhiteSpace(requestContext.Request.ContentType) && requestContext.Request.ContentType.ToLower().Contains("multipart"))
                        {
                            requestBodyBytes = await requestBodyBytes.GetMultipartBodyBytes(requestContext.Request.ContentType, logger);
                            if (requestBodyBytes == null)
                                return AuthenticateResult.Fail($"InvalidSignature For {apiKey}", SignatureAuthenticationErrors.InvalidSignature(apiKey));
                        }

                    else if (!string.IsNullOrWhiteSpace(requestContext.Request?.ContentType) && requestContext.Request.ContentType.ToLower().Contains("urlencoded"))
                    {
                        requestBodyBytes = HttpUtility.UrlDecodeToBytes(requestBodyBytes);
                        if (requestBodyBytes == null)
                            return AuthenticateResult.Fail($"InvalidSignature For {apiKey}", SignatureAuthenticationErrors.InvalidSignature(apiKey));
                    }

                        using var rsa = new RSACryptoServiceProvider();
                        rsa.FromXmlString(client.PublicKey);

                        var uri = new Uri($"{requestContext.Request.Scheme}://{requestContext.Request.Host.Value}{requestContext.Request.Path}{requestContext.Request.QueryString}");
                        isVerifiedSign = IsVerified(rsa, apiKey, signature, uri, requestBodyBytes, requestContext, logger);
                    }
                }


                if (isVerifiedSign)
                {
                    var claims = new List<Claim>
                    {
                        new Claim(Constants.Claims.ApiKey, apiKey),
                        new Claim(Constants.Claims.CustomerId, client.CustomerId.ToString(), ClaimValueTypes.Integer32),
                        new Claim(Constants.Claims.ClientId, client.Id.ToString(), ClaimValueTypes.Integer32)
                    };
                    var principal = new ClaimPrincipal(new ClaimIdentity(claims));
                    var ticket = new AuthenticationTicket(principal, Constants.Authentication.DigitalSignature);
                    return AuthenticateResult.Success(ticket, client);
                }
                else
                {
                    return AuthenticateResult.Fail($"InvalidSignature For {apiKey}", SignatureAuthenticationErrors.InvalidSignature(apiKey));
                }
            }
            catch (ServiceBusClientException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.LogInformation(ex, "SignatureAuthenticationError");
				return null;
            }
        }
		private bool IsVerified(RSACryptoServiceProvider rsa, string apiKey, string signature, Uri uri, byte[] requestBodyBytes, RequestContext requestContext, ILogger logger)
        {

            requestBodyBytes = requestBodyBytes == null ? new byte[0] : requestBodyBytes;
            var pathAndQuery = uri.PathAndQuery;
            var isValid = IsBytesVerified();
            if (isValid)
                return true;

            pathAndQuery = Regex.Replace(uri.ToString(), uri.Scheme + "://" + uri.Authority, "");
            var deprecatedVerified = IsBytesVerified();
            if (deprecatedVerified)
            {
                logger.LogInformation($"DeprecatedPath&QueryFor:{apiKey}");
            }
            return deprecatedVerified;

            bool IsBytesVerified()
            {
                var dataBytesToSign = $"{requestContext.Request.Method.ToUpper()}#{pathAndQuery}#{apiKey}#".ConvertToBytes().Concat(requestBodyBytes).ToArray();

                return VerifyData(dataBytesToSign, Convert.FromBase64String(signature), rsa, HashAlgorithmName.SHA1);
            }

        }
        private bool VerifyData(byte[] dataToVerify, byte[] signedData, RSACryptoServiceProvider rsaProvider, HashAlgorithmName hashAlgorithmName)
        {
            return rsaProvider.VerifyData(dataToVerify, hashAlgorithmName.Name, signedData);
        }

    }
}