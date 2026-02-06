using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Simulator.Shared.Extensions;
using Simulator.Shared.Helpers;
using Simulator.Shared.Models.EncryptionModels;
using Simulator.Shared.Models.TemplateModels;
using System;
using Simulator.Shared.Interfaces;
using System.Threading.Tasks;
using System.Collections.Generic;
using Simulator.Shared.Models.EntityModels;
using Simulator.Shared.Models;
using System.Linq;
using System.Web;
using System.Security.Cryptography;
using Simulator.Shared.Enums;
using Simulator.Shared.Models.ContextModels;
using HttpMethod = Simulator.Shared.Enums.HttpMethod;

namespace Simulator.Infrastructure
{
    public class HarimHandler : IHarimHandler
    {
        private readonly IAuthenticationHandler _authenticationHandler;
        public HarimHandler(IAuthenticationHandler authenticationHandler)
        {
            _authenticationHandler = authenticationHandler;
        }
        public async Task<HandlerResult<string>> CreatePlainRequestBodyV2(string KeyValue, HarimTemplate harimTemplate, string privateKeyPem, ILogger logger)
        {
            string plainText = string.Empty;
            try
            {
                JObject keyValue = JObject.Parse(KeyValue);

                foreach (var item in harimTemplate.DynamicProps)
                {
                    if (keyValue?.Property(item, StringComparison.OrdinalIgnoreCase) != null)
                    {
                        keyValue.Property(item, StringComparison.OrdinalIgnoreCase).Remove();
                    }
                }

                foreach (var item in harimTemplate.EncryptedProps)
                {
                    if (keyValue?.Property(item, StringComparison.OrdinalIgnoreCase) != null)
                    {
                        keyValue.Property(item, StringComparison.OrdinalIgnoreCase).Remove();

                        var otpReq = JsonConvert.DeserializeObject<OtpRequestV2>(KeyValue).encOtpRequestData;
                        plainText = (keyValue.ToString() + EncryptionHelper.DecryptAes(otpReq, privateKeyPem, logger)).RemoveExtraCharacter();
                    }
                }

                return await HandlerResultSuccess<string>.Create(plainText);
            }
            catch (Exception ex)
            {
                logger.LogError($"HarimDecryptionExc: {ex.Message}");
                return await HandlerResultFailed<string>.Create(message: $"HarimDecryptionExc: {ex.Message}");
            }
        }
        public async Task<HandlerResult<string>> CreatePlainRequestBodyV1(string KeyValue, HarimTemplate harimTemplate, string privateKeyPem, ILogger logger)
        {
            string plainText = string.Empty;
            try
            {
                JObject keyValue = JObject.Parse(KeyValue);

                foreach (var item in harimTemplate.DynamicProps)
                {
                    if (keyValue?.Property(item, StringComparison.OrdinalIgnoreCase) != null)
                    {
                        keyValue.Property(item, StringComparison.OrdinalIgnoreCase).Remove();
                    }
                }

                foreach (var item in harimTemplate.EncryptedProps)
                {
                    if (keyValue?.Property(item, StringComparison.OrdinalIgnoreCase) != null)
                    {
                        keyValue.Property(item, StringComparison.OrdinalIgnoreCase).Remove();

                        var otpReq = JsonConvert.DeserializeObject<OtpRequestV1>(KeyValue).encCardInfo;
                        plainText = (keyValue.ToString() + EncryptionHelper.DecryptAes(otpReq, privateKeyPem, logger)).RemoveExtraCharacter();
                    }
                }

                return await HandlerResultSuccess<string>.Create(plainText);
            }
            catch (Exception ex)
            {
                logger.LogError($"HarimDecryptionExc: {ex.Message}");
                return await HandlerResultFailed<string>.Create(message: $"HarimDecryptionExc: {ex.Message}");
            }
        }

        public async Task<HandlerResult<bool>> CheckHarimAuthAndSign(Dictionary<string, string[]> headers, string sharedSecret, RequestContext httpContext, RequestSpec reqSpec, ModuleApi api, ILogger logger)
        {
            var authResult = await _authenticationHandler.AuthenticateAsync(headers, sharedSecret, logger);

            if (!authResult.ResultData)
            {
                logger.SimulatedContent(authResult.Message);

                var message = api.Template?.SPResponse?.FirstOrDefault(sp => sp.KeyCell == "AuthenticationFailed")?.KeyValue;
                if (message == null)
                    message = "AuthenticationFailed";

                return await HandlerResultFailed<bool>.Create(message: message);
            }
            else
                logger.SimulatedContent("HarimAuthorizationSucceeded");

            if (!httpContext.Request.Headers.ContainsKey("Signature"))
            {
                logger.SimulatedContent("HarimSignatureHeaderNotFound");
                var message = api.Template?.SPResponse?.FirstOrDefault(sp => sp.KeyCell == "SignatureHeaderNotFound")?.KeyValue;
                if (message == null)
                    message = "SignatureHeaderNotFound";
                return await HandlerResultFailed<bool>.Create(message: message);
            }

            if (!httpContext.Request.Headers.ContainsKey("SignedHeaders"))
            {
                logger.SimulatedContent("HarimSignedHeadersNotFound");
                var message = api.Template?.SPResponse?.FirstOrDefault(sp => sp.KeyCell == "SignedHeadersNotFound")?.KeyValue;
                if (message == null)
                    message = "SignedHeadersNotFound";
                return await HandlerResultFailed<bool>.Create(message: message);
            }

            if (!httpContext.Request.Headers.ContainsKey("host"))
            {
                logger.SimulatedContent("HarimHostHeaderNotFound");
                var message = api.Template?.SPResponse?.FirstOrDefault(sp => sp.KeyCell == "HostHeaderNotFound")?.KeyValue;
                if (message == null)
                    message = "HostHeaderNotFound";
                return await HandlerResultFailed<bool>.Create(message: message);
            }
            if (api.Template.Name.ToLower() == "harimv1")
            {
                var templateContent = JsonConvert.DeserializeObject<HarimTemplate>(api.Template.Content);
                reqSpec.Path = templateContent.EndPointUri;
            }
            var verifyResult = await VerifyHarimSign(headers, reqSpec.Body, '/' + reqSpec.Path, api.PublicKey, reqSpec.HttpMethod, logger, reqSpec.QueryString);

            if (!verifyResult.ResultData)
            {
                logger.SimulatedContent($"HarimSignatureHeaderSent:{httpContext.Request.Headers["Signature"]}");
                logger.SimulatedContent("HarimSignNotVerified,SignatureHeaderNotValid");
                var message = api.Template?.SPResponse?.FirstOrDefault(sp => sp.KeyCell == "SignatureHeaderNotValid")?.KeyValue;
                if (message == null)
                    message = "SignatureHeaderNotValid";
                return await HandlerResultFailed<bool>.Create(message: message);
            }
            else
                logger.SimulatedContent("SignatureVerified");

            return await HandlerResultSuccess<bool>.Create(true);
        }

        public async Task<HandlerResult<bool>> VerifyHarimSign(Dictionary<string, string[]> requestHeaders, string body, string uri, string publicKey, HttpMethod httpMethod, ILogger logger, string queryString = null)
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
                                            .Select(a => new { Key = a.Key.ToLower(), Value = a.Value.FirstOrDefault().ToString().Trim().Replace(" ", "").Replace("  ", "").Replace("\t", "") })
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
                logger.LogError($"HarimSignVerificationExc: {ex.Message}");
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