using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using Org.BouncyCastle.Crypto;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TokenCryptography;
using ServiceBus.ApiGateway.Core.Infra.Authentication;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;

namespace Mediator.Authentication.OAuth2
{
	public class Mediator : IAuthenticationMediator
	{
		public async Task<AuthenticateResult> AuthenticateAsync(RequestContext requestContext, IRequestManager requestManager, ILogger logger)
		{
			var token = requestContext.Request.Headers.GetValue("OAuth-2").FirstOrDefault();
			var signature = requestContext.Request.Headers.GetValue("Signature").FirstOrDefault();
			var oAuthLog = string.IsNullOrEmpty(token) ? string.Empty : "*****";
			logger.LogDebug($"OAuth2Handler started. Token:{oAuthLog}");

			if (token == null)
				return AuthenticateResult.Fail("NoOAuth2Header", OAuth2AuthenticationErrors.NoOAuth2Header);

			requestContext.Items.Add("OAuth-2Token", token);

			var signatureHeaderEnable = (await requestManager.GetMediatorServiceOption("OauthVerifySignatureEnable")).ToSafeBool();
			Dictionary<string, object> payload;

			var publicKeys = await requestManager.GetMediatorServiceOption("OauthPublicKeys");
			if (string.IsNullOrWhiteSpace(publicKeys))
			{
				try
				{
					//var rsaPrivateKey = new CspParameters { KeyContainerName = "OAuthPrivateKey" };
					var rsaPublicKey = await requestManager.GetMediatorServiceOption("OauthPublicKey");
					var rsaPrivateKey = await requestManager.GetMediatorServiceOption("OAuthPrivateKey");

					//using var cryptoPrivate = new RSACryptoServiceProvider(rsaPrivateKey);
					//var privateParam = cryptoPrivate.ExportParameters(true);
					//using var rsa = RSA.Create(2048);
					//rsa.ImportParameters(privateParam);

					using var cryptoPrivate = new RSACryptoServiceProvider();
					cryptoPrivate.FromXmlString(rsaPrivateKey);
					var privateParam = cryptoPrivate.ExportParameters(true);
					using var rsa = RSA.Create(2048);
					rsa.ImportParameters(privateParam);

					using var cryptoPublic = new RSACryptoServiceProvider();
					cryptoPublic.FromXmlString(rsaPublicKey);
					var publicParam = cryptoPublic.ExportParameters(false);


					var tokenPayload = Jwt.DecryptByte(token, rsa, JweAlgorithm.RSA_OAEP_256, JweEncryption.A128CBC_HS256, publicParam);

					logger.LogInformation($"payload:{tokenPayload.ConvertToString()}");
					payload = tokenPayload.ConvertToString().JsonDeserialize<Dictionary<string, object>>();

					if (payload.TryGetValue("exp", out var exp) && IsExpired(Convert.ToDouble(exp)))
						return AuthenticateResult.Fail("TokenExpired", OAuth2AuthenticationErrors.TokenExpired(token));
				}
				catch (Exception ex)
				{
					logger.LogError($"Oauth2 TokenDecryptionFailed. Error:{ex.Message}", ex);
					return AuthenticateResult.Fail("TokenDecryptionException", OAuth2AuthenticationErrors.TokenDecryptionException(token));
				}
			}
			else
			{
				try
				{
					var oauthPubKeys = JsonConvert.DeserializeObject<JsonWebKeySet>(publicKeys);
					var keys = GetSecurityKeys(oauthPubKeys);
					JwtSecurityToken jwt;
					var isDecrypted = ValidateToken(token, keys, logger, out jwt);
					if (!isDecrypted)
						return AuthenticateResult.Fail("TokenDecryptionException", OAuth2AuthenticationErrors.TokenDecryptionException(token));

					requestContext.Items.Add("OAuth-2Jwt", jwt);

					payload = new Dictionary<string, object>();
					foreach (var claim in jwt.Claims)
						if (!payload.ContainsKey(claim.Type))
							if (jwt.Claims.Count(m => m.Type == claim.Type) > 1)
								payload.Add(claim.Type, jwt.Claims.Where(m => m.Type == claim.Type).Select(m => m.Value).ToArray());
							else payload.Add(claim.Type, (object)claim.Value);


					//payload = jwt.Claims.ToDictionary(k => k.Type, v => (object)v.Value);
					logger.LogInformation($"payload:{payload.ToSafeJson()}");
				}
				catch (Exception ex)
				{
					logger.LogError($"Oauth2 TokenDecryptionFailed. Error:{ex.Message}", ex);
					return AuthenticateResult.Fail("TokenDecryptionException", OAuth2AuthenticationErrors.TokenDecryptionException(token));
				}
			}

			var client = await requestManager.GetClientBySsoIdAsync(payload.GetValue("azp").ToSafeString().Replace(@"\""", ""));

			if (signatureHeaderEnable)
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
						}
						catch (MediatorException ex)
						{
							logger.LogWarning(ex, ex.Message);
							return AuthenticateResult.Fail("InvalidSignature", OAuth2AuthenticationErrors.InvalidSignature(client.ApiKey));
						}
						catch (Exception ex)
						{
							logger.LogError(ex, ex.Message);
							return AuthenticateResult.Fail("InvalidSignature", OAuth2AuthenticationErrors.InvalidSignature(client.ApiKey));
						}
					}
					else if (!string.IsNullOrWhiteSpace(requestContext.Request?.ContentType) &&
									!requestContext.Request.ContentType.ToLower().Contains("urlencoded"))
					{
						try
						{
							var authenticator = new LargeFileAuthenticator();
							authenticator.Authenticate(requestContext, client, logger);
						}
						catch (MediatorException ex)
						{
							logger.LogWarning(ex, ex.Message);
							return AuthenticateResult.Fail("InvalidSignature", OAuth2AuthenticationErrors.InvalidSignature(client.ApiKey));
						}
						catch (Exception ex)
						{
							logger.LogError(ex, ex.Message);
							return AuthenticateResult.Fail("InvalidSignature", OAuth2AuthenticationErrors.InvalidSignature(client.ApiKey));
						}
					}
					else
						return AuthenticateResult.Fail("InvalidSignature", OAuth2AuthenticationErrors.InvalidSignature(client.ApiKey));

				}
				else
				{
					var requestBodyBytes = requestContext.Request.Body;

					if (!string.IsNullOrWhiteSpace(requestContext.Request.ContentType) && requestContext.Request.ContentType.ToLower().Contains("multipart"))
					{
						requestBodyBytes = await requestBodyBytes.GetMultipartBodyBytes(requestContext.Request.ContentType, logger);
						if (requestBodyBytes == null)
							return AuthenticateResult.Fail("InvalidSignature", OAuth2AuthenticationErrors.InvalidSignature(client.ApiKey));
					}

					else if (!string.IsNullOrWhiteSpace(requestContext.Request?.ContentType) && requestContext.Request.ContentType.ToLower().Contains("urlencoded"))
					{
						requestBodyBytes = HttpUtility.UrlDecodeToBytes(requestBodyBytes);
						if (requestBodyBytes == null)
							return AuthenticateResult.Fail("InvalidSignature", OAuth2AuthenticationErrors.InvalidSignature(client.ApiKey));
					}

					var uri = new Uri($"{requestContext?.Request?.Scheme}://{requestContext?.Request?.Host.Value}{requestContext?.Request?.Path}{requestContext?.Request?.QueryString}");

					using var rsaSign = new RSACryptoServiceProvider();
					rsaSign.FromXmlString(client.PublicKey);

					if (!VerifyDataSignature(rsaSign, client.ApiKey, signature, uri, requestBodyBytes, logger, requestContext))
						return AuthenticateResult.Fail("InvalidSignature", OAuth2AuthenticationErrors.InvalidSignature(client.ApiKey));
				}
			}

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

		#region PrivateMethods

		private bool VerifyDataSignature(RSACryptoServiceProvider rsa, string apiKey, string signature, Uri uri, byte[] requestBodyBytes, ILogger logger, RequestContext requestContext)
		{
			var pathAndQuery = uri.PathAndQuery;
			var isValid = IsBytesVerified();
			if (isValid)
				return true;

			pathAndQuery = Regex.Replace(uri.ToString(), uri.Scheme + "://" + uri.Authority, "");
			var deprecatedVerified = IsBytesVerified();
			if (deprecatedVerified)
				logger.LogDebug($"Deprecated Path&Query. ApiKey: {apiKey}");

			return deprecatedVerified;

			bool IsBytesVerified()
			{
				var dataBytesToSign = $"{requestContext.Request.Method.ToUpper()}#{pathAndQuery}#".ConvertToBytes().Concat(requestBodyBytes).ToArray();
				return VerifyData(dataBytesToSign, Convert.FromBase64String(signature), rsa, HashAlgorithmName.SHA1);
			}
		}

		private bool IsExpired(double exp)
		{
			var dtDateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, System.DateTimeKind.Utc);
			dtDateTime = dtDateTime.AddSeconds(exp).ToLocalTime();
			if (dtDateTime.CompareTo(DateTime.Now) < 0)
				return true;
			return false;
		}

		private bool VerifyData(byte[] dataToVerify, byte[] signedData, RSACryptoServiceProvider rsaProvider, HashAlgorithmName hashAlgorithmName)
		{
			return rsaProvider.VerifyData(dataToVerify, hashAlgorithmName.Name, signedData);
		}

		private List<SecurityKey> GetSecurityKeys(JsonWebKeySet jsonWebKeySet)
		{
			var keys = new List<SecurityKey>();

			foreach (var key in jsonWebKeySet.Keys)
			{
				keys.Add(JsonWebKey.Create(key.ToSafeJson()));
			}

			return keys;
		}

		private bool ValidateToken(string token, ICollection<SecurityKey> signingKeys, ILogger logger, out JwtSecurityToken jwt)
		{
			var validationParameters = new TokenValidationParameters
			{
				ValidateIssuer = false,
				ValidateAudience = false,
				ValidateIssuerSigningKey = true,
				IssuerSigningKeys = signingKeys,
				ValidateLifetime = true
			};

			try
			{
				var tokenHandler = new JwtSecurityTokenHandler();
				tokenHandler.ValidateToken(token, validationParameters, out SecurityToken validatedToken);
				jwt = (JwtSecurityToken)validatedToken;

				return true;
			}
			catch (SecurityTokenValidationException ex)
			{
				logger.LogWarning(ex, $"OAuth Token not validate. token: {token}");
				jwt = null;
				return false;
			}
		}

		#endregion
	}
}