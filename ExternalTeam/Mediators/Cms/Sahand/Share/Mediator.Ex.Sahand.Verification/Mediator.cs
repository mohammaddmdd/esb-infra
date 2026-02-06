using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using Mediator.Ex.Sahand.Verification.Models;
using Mediator.Ex.Sahand.Verification.Helpers;
using Mediator.Ex.Sahand.Verification.Models.SubModels;
using System.Linq;
using System.Collections.Generic;
using System.Web;

namespace Mediator.Ex.Sahand.Verification
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = TryToCreateInput(dispatcherMessage, requestManager, logger);
                if (!string.IsNullOrEmpty(inputRequest.badParam))
                    throw new MediatorException(inputRequest.badParam, 1038);

                var outputRequest = TryToCreateOutput(inputRequest.body, dispatcherMessage, logger);
                if (!string.IsNullOrEmpty(outputRequest.badParam))
                {
                    dispatcherMessage.EndPointResponse = SahandResponseModel.SetCryptographyError(outputRequest.badParam).ToJson();
                    return;
                }

                dispatcherMessage.SetExtraValue("DecryptedRequest", outputRequest.body?.ToSafeString());
                logger.LogInformation($"*** DecryptedRequest Set ExtraValue : {outputRequest.body?.ToSafeString()}");
                dispatcherMessage.IsPreMediationStep = true;
            }
            catch (MediatorException ex)
            {
                logger.MediatorInFlowCatch($"*** MediatorException In Verification : {ex.Message}");
                logger.LogWarning($"{ex.Message} Problem");
                dispatcherMessage.EndPointResponse = CreateFailedResponse(ex.Message);
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch($"*** Exception In Verification : {ex.Message}");
                logger.MediatorInFlowCatch(ex.Message, ex);
                dispatcherMessage.EndPointResponse = SahandResponseModel.SetGlobalError().ToJson();
            }
        }

        #region PrivateMethods

        private (string badParam, JObject body) TryToCreateInput(DispatcherMessage dispatcherMessage, IRequestManager requestManager, ILogger logger)
        {
            try
            {
                if (!dispatcherMessage.RequestHeaders.ContainsKey("Signature"))
                {
                    logger.LogWarning("Signature notExistInHeader");
                    return ("SignatureHeader", null);
                }

                if (!dispatcherMessage.RequestHeaders.ContainsKey("SignedHeaders"))
                {
                    logger.LogWarning("SignedHeaders notExistInHeader");
                    return ("SignedHeaders", null);
                }

                if (!dispatcherMessage.RequestHeaders.ContainsKey("host"))
                {
                    logger.LogWarning("host notExistInHeader");
                    return ("hostHeader", null);
                }

                var signedHeadersValue = dispatcherMessage.RequestHeaders?.FirstOrDefault(x => x.Key == "SignedHeaders").Value?.FirstOrDefault();

                if (!string.IsNullOrWhiteSpace(signedHeadersValue))
                {
                    if (!dispatcherMessage.StaticValues.TryGetValue("ExSahand-Verification-ExtraHeaders", out var extraHeaders) || string.IsNullOrWhiteSpace(extraHeaders))
                        extraHeaders = dispatcherMessage.ApiOptions["ExSahand-Verification-ExtraHeaders"];

                    var signedHeaders = string.Join(";", signedHeadersValue.SplitString(";").Except(extraHeaders.SplitString(",")));
                    dispatcherMessage.RequestHeaders.FirstOrDefault(x => x.Key == "SignedHeaders").Value[0] = signedHeaders;
                }


                var verifyResult = VerifySign(dispatcherMessage, logger, dispatcherMessage.RequestResponse.RequestUri.PathAndQuery, dispatcherMessage.Client.PublicKey);

                if (!verifyResult)
                {
                    logger.LogWarning("verifyResult notSuccess!");
                    return ("verifysign", null);
                }

                if (!CommonHelper.TryParseJObject(dispatcherMessage.BodyBytes.ConvertToString(), out var jObject))
                    return ("parsejobject", null);

                return (string.Empty, jObject);
            }
            catch (Exception ex)
            {
                logger.LogError($"CreateInput exception:{ex.Message}");
                throw;
            }
        }

        public static bool VerifySign(DispatcherMessage dispatcherMessage, ILogger logger, string uri, string publicKey, string queryString = null)
        {
            try
            {
                logger.LogInformation("VerifySign");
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
                var signHeaders = dispatcherMessage.RequestHeaders.Any(a => a.Key.ToLowerInvariant() == "signedheaders")
                    ? dispatcherMessage.RequestHeaders.First(a => a.Key.ToLowerInvariant() == "signedheaders").Value.FirstOrDefault()?.ToString()
                    : "";

                IEnumerable<KeyValuePair<string, string[]>> filteredHeaders = new List<KeyValuePair<string, string[]>>();
                if (!string.IsNullOrWhiteSpace(signHeaders))
                    filteredHeaders = dispatcherMessage.RequestHeaders
                        .Where(a => signHeaders.Split(';').Contains(a.Key.ToLower()));

                if (filteredHeaders.Any())
                    canonicalHeaders = filteredHeaders
                                            .Select(a => new { Key = a.Key.ToLower(), Value = a.Value.FirstOrDefault().ToString().Trim().Replace(" ", "").Replace("  ", "").Replace("\t", "") })
                                            .OrderBy(a => a.Key)
                                            .Select(a => a.Key + ":" + a.Value)
                                            .Aggregate((a, b) => a + "\n" + b) + "\n";

                var canonicalRequestParams = new[] {
                    dispatcherMessage.HttpMethod.ToString().ToUpper(),
                    uri,
                    requestParameters,
                    canonicalHeaders,
                    signHeaders,
                    dispatcherMessage.BodyBytes.ConvertToString().ToSha256()
                 };

                var canonicalRequestString = canonicalRequestParams.Aggregate((a, b) => a + "\n" + b);              
                var canonicalRequest = canonicalRequestString.ToSha256();
                var signHeader = dispatcherMessage.RequestHeaders.First(a => a.Key == "Signature").Value.First();

                logger.LogInformation($"canonicalReq: {canonicalRequestString} canonicalCreate: {canonicalRequest}");
                logger.LogInformation($"VerifySign signHeader: {signHeader}");
                return canonicalRequest.Verify(signHeader, publicKey);
            }
            catch (Exception ex)
            {
                logger.LogError($"VerifySign exception:{ex.Message}");
                throw;
            }
        }

        private (string badParam, JObject body) TryToCreateOutput(JObject jObject, DispatcherMessage dispatcherMessage, ILogger logger)
        {
            foreach (var property in jObject.Properties())
            {
                if (property.Name.StartsWith("enc", StringComparison.OrdinalIgnoreCase))
                {
                    try
                    {
                        jObject[property.Name] = DecryptParam(jObject[property.Name]?.ToString()?.JsonDeserialize<DigitalEnvelope>(), dispatcherMessage, logger);
                    }
                    catch (Exception)
                    {
                        return (property.Name, null);
                    }
                }
            }
            return (string.Empty, jObject);
        }

        private string DecryptParam(DigitalEnvelope encData, DispatcherMessage dispatcherMessage, ILogger logger) =>
         EncryptionHelper.DecryptAes(encData, dispatcherMessage.ApiOptions["SahandIssuerPrivateKeyPem"], logger);

        private string CreateFailedResponse(string headerKey)
        {
            return headerKey.ToLower() switch
            {
                "signatureheader" => SahandResponseModel.SetSignatureNotFound().ToJson(),
                "signedheaders" => SahandResponseModel.SetSignedHeadersNotFound().ToJson(),
                "hostheader" => SahandResponseModel.SetHostNotFound().ToJson(),
                "verifysign" => SahandResponseModel.SetSignatureNotFound().ToJson(),
                "parsejobject" => SahandResponseModel.SetInvalidJsonFormat().ToJson(),
                _ => SahandResponseModel.SetGlobalError().ToJson(),
            };
        }

        #endregion
    }
}
