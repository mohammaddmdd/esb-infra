using System;
using System.Web;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Simulator.Shared.Enums;
using System.Threading.Tasks;
using Simulator.Shared.Models;
using Simulator.Shared.Helpers;
using System.Collections.Generic;
using Simulator.Shared.Extensions;
using Simulator.Shared.Interfaces;
using System.Security.Cryptography;
using Microsoft.Extensions.Logging;
using Simulator.Shared.Models.EntityModels;
using Simulator.Shared.Models.ContextModels;
using Simulator.Shared.Models.TemplateModels;
using Simulator.Shared.Models.EncryptionModels;
using HttpMethod = Simulator.Shared.Enums.HttpMethod;


namespace Simulator.Infrastructure
{
    public class SahandHandler : ISahandHandler
    {
        private readonly IAuthenticationHandler _authenticationHandler;
        public SahandHandler(IAuthenticationHandler authenticationHandler)
        {
            _authenticationHandler = authenticationHandler;
        }

        public async Task<HandlerResult<string>> CreatePlainRequestBody(string KeyValue, SahandTemplate template, string privateKeyPem, ILogger logger)
        {
            string plainText = string.Empty;
            try
            {
                JObject keyValue = JObject.Parse(KeyValue);

                foreach (var item in template.DynamicProps)
                {
                    if (keyValue?.Property(item, StringComparison.OrdinalIgnoreCase) != null)
                    {
                        keyValue.Property(item, StringComparison.OrdinalIgnoreCase).Remove();
                    }
                }

                foreach (var item in template.EncryptedProps)
                {
                    if (keyValue?.Property(item, StringComparison.OrdinalIgnoreCase) != null)
                    {
                        keyValue.Property(item, StringComparison.OrdinalIgnoreCase).Remove();

                        var encCardInfo = JsonConvert.DeserializeObject<ManaRequest>(KeyValue).encCardInfo;
                        plainText = (keyValue.ToString() + EncryptionHelper.DecryptAes(encCardInfo, privateKeyPem, logger)).RemoveExtraCharacter();
                    }
                }

                return await HandlerResultSuccess<string>.Create(plainText);
            }
            catch (Exception ex)
            {
                logger.LogError($"SahandDecryptionExc: {ex.Message}");
                return await HandlerResultFailed<string>.Create(message: $"SahandDecryptionExc: {ex.Message}");
            }
        }
        public async Task<HandlerResult<bool>> CheckAuthAndSign(Dictionary<string, string[]> headers, string sahandUsername, string sahandSharedSecret,string endPointUri, RequestContext httpContext, RequestSpec reqSpec, ModuleApi api, ILogger logger)
        {
            var authResult = await _authenticationHandler.SahandBasicAuthenticateAsync(headers, sahandUsername, sahandSharedSecret, logger);

            if (!authResult.ResultData)
            {
                logger.SimulatedContent(authResult.Message);

                var message = api.Template?.SPResponse?.FirstOrDefault(sp => sp.KeyCell == "AuthenticationFailed")?.KeyValue;
                if (message == null)
                    message = "AuthenticationFailed";

                return await HandlerResultFailed<bool>.Create(message: message);
            }
            else
                logger.SimulatedContent("SahandAuthorizationSucceeded");

            if (!httpContext.Request.Headers.ContainsKey("Signature"))
            {
                logger.SimulatedContent("SignatureHeaderNotFound");
                var message = api.Template?.SPResponse?.FirstOrDefault(sp => sp.KeyCell == "SignatureHeaderNotFound")?.KeyValue;
                if (message == null)
                    message = "SignatureHeaderNotFound";
                return await HandlerResultFailed<bool>.Create(message: message);
            }

            if (!httpContext.Request.Headers.ContainsKey("SignedHeaders"))
            {
                logger.SimulatedContent("SahandSignedHeadersNotFound");
                var message = api.Template?.SPResponse?.FirstOrDefault(sp => sp.KeyCell == "SignedHeadersNotFound")?.KeyValue;
                if (message == null)
                    message = "SignedHeadersNotFound";
                return await HandlerResultFailed<bool>.Create(message: message);
            }

            if (!httpContext.Request.Headers.ContainsKey("Accept"))
            {
                logger.SimulatedContent("AcceptHeaderNotFound");
                var message = api.Template?.SPResponse?.FirstOrDefault(sp => sp.KeyCell == "AcceptHeaderNotFound")?.KeyValue;
                if (message == null)
                    message = "AcceptHeaderNotFound";
                return await HandlerResultFailed<bool>.Create(message: message);
            }

            if (!httpContext.Request.Headers.ContainsKey("host"))
            {
                logger.SimulatedContent("HostHeaderNotFound");
                var message = api.Template?.SPResponse?.FirstOrDefault(sp => sp.KeyCell == "HostHeaderNotFound")?.KeyValue;
                if (message == null)
                    message = "HostHeaderNotFound";
                return await HandlerResultFailed<bool>.Create(message: message);
            }

            var uri = reqSpec.Path.Contains(endPointUri) ? reqSpec.Path.Remove(0, endPointUri.Length):$"/{reqSpec.Path}";
            var verifyResult = await VerifySignature(headers, reqSpec.Body, uri, api.PublicKey, reqSpec.HttpMethod, logger, reqSpec.QueryString);

            if (!verifyResult.ResultData)
            {
                logger.SimulatedContent($"SahandSignatureHeaderSent:{httpContext.Request.Headers["Signature"]}");
                logger.SimulatedContent("SahandSignNotVerified,SignatureHeaderNotValid");
                var message = api.Template?.SPResponse?.FirstOrDefault(sp => sp.KeyCell == "SignatureHeaderNotValid")?.KeyValue;
                if (message == null)
                    message = "SignatureHeaderNotValid";
                return await HandlerResultFailed<bool>.Create(message: message);
            }
            else
                logger.SimulatedContent("SignatureVerified");

            return await HandlerResultSuccess<bool>.Create(true);
        }

        private async Task<HandlerResult<bool>> VerifySignature(Dictionary<string, string[]> requestHeaders, string body, string uri, string publicKey, HttpMethod httpMethod, ILogger logger, string queryString = null)
        {
            try
            {
                var requestParameters = !string.IsNullOrWhiteSpace(queryString) ?
                queryString.Split('&')
                    .Select(a => new
                    {
                        Key = HttpUtility.UrlEncode(a.Split('=')[0]),
                        Value = HttpUtility.UrlEncode(a.Split('=').Length == 2 ? a.Split('=')[1] : "")
                    })
                    .OrderBy(a => a.Key)
                    .Select(a => a.Key + "=" + a.Value)
                    .Aggregate((a, b) => a + "&" + b) : "";

                var canonicalHeaders = "\n";
                var signHeaders = requestHeaders.Any(a => a.Key.ToLowerInvariant() == "signedheaders")
                    ? requestHeaders.First(a => a.Key.ToLowerInvariant() == "signedheaders").Value.FirstOrDefault()?.ToString()
                    : "";

                IEnumerable<KeyValuePair<string, string[]>> filteredHeaders = new List<KeyValuePair<string, string[]>>();
                if (!string.IsNullOrWhiteSpace(signHeaders))
                    filteredHeaders = requestHeaders
                        .Where(a => signHeaders.Split(';').Contains(a.Key.ToLower()));

                if (filteredHeaders.Any())
                    canonicalHeaders = filteredHeaders
                                            .Select(a => new { Key = a.Key.ToLower(), Value = a.Value.FirstOrDefault().ToString().Trim().Replace("\t", "") })
                                            .OrderBy(a => a.Key)
                                            .Select(a => a.Key + ":" + a.Value)
                                            .Aggregate((a, b) => a + "\n" + b) + "\n";

                var canonicalRequestParams = new[] {
                httpMethod.ToString().ToUpper(),
                uri,
                requestParameters,
                canonicalHeaders,
                signHeaders,
                body.ToSha256()
            };

                var canonicalRequestString = canonicalRequestParams.Aggregate((a, b) => a + "\n" + b);
                var canonicalRequest = canonicalRequestString.ToSha256();

                logger.LogInformation($"ExpectedCanonicalRequestString: {canonicalRequestString}");
                logger.LogInformation($"ExpectedCanonicalRequestHash: {canonicalRequest}");

                return await HandlerResultSuccess<bool>.Create(Verify(canonicalRequest, requestHeaders.First(a => a.Key == "Signature").Value.First(), publicKey));
            }
            catch (Exception ex)
            {
                logger.LogError($"SahandSignVerificationExc: {ex.Message}");
                return await HandlerResultFailed<bool>.Create(message: ex.Message);
            }
        }
        private static bool Verify(string text, string signature, string key)
        {
            var provider = new RSACryptoServiceProvider();
            provider.FromXmlString(key);
            var hash = text.ToHashText();

            var result = provider.VerifyHash(hash, CryptoConfig.MapNameToOID("SHA1"), signature.FromHex());
            return result;
        }
    }
}
