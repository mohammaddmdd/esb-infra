using HeaderHelper = Mediator.Ex.Barat.GetBaratCode.Helpers.HeaderHelper;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Mediator.Ex.Barat.GetBaratCode.Helpers;
using Mediator.Ex.Barat.GetBaratCode.Models;
using Mediator.Ex.Barat.GetBaratCode.Shared;
using Microsoft.Extensions.Logging;
using System.Text;
using System.Security.Cryptography;
using Jose;
using System.Security.Cryptography.X509Certificates;

//ESBEX-3406
namespace Mediator.Ex.Barat.GetBaratCode
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var baratToken = dispatcherMessage.GetExtraValue<string>(MediatorConst.TokenValue);
                if (string.IsNullOrWhiteSpace(baratToken))
                    throw new MediatorException("BaratTokenIsEmpty", (int)RsCodeType.UnknownError);

                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var outputRequest = OutputRequest.Create(inputRequest).ToSafeJson();

                //var publicKey = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.PublicKey);
                //var privateKey = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.PrivateKey);                
                //var encryptedOutputRequest = EncryptionHelper.EncryptData(outputRequestToEncrypt, publicKey, logger);
                //var decryptedData = EncryptionHelper.DecryptData(encryptedOutputRequest, privateKey, logger);
                //var contentLength = encryptedOutputRequest.Length.ToSafeString();
                //var contentLength = outputRequestToEncrypt.Length.ToSafeString(); new
                //var digest = dispatcherMessage.BodyBytes.ConvertToString().ToSha256(); old
                var bodyHash = outputRequest.ConvertToBytes();
                using var sha256Hash = SHA256.Create();
                var digest = $"SHA-256={Convert.ToBase64String(sha256Hash.ComputeHash(bodyHash))}";

                //var digest = outputRequest.ToSha256();
                var host = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.HostValue);
                var connection = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ConnectionValue);
                var certificate = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.BaratCertificate);

                await CalculateHeaderAsync(dispatcherMessage, requestManager, logger, cacheService, baratToken, digest, certificate, outputRequest);

                dispatcherMessage.SecondaryBodyBytes = bodyHash;
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("ResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                //var privateKey = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ResponsePrivateKey);
                //var decryptedResponse = EncryptionHelper.DecryptData(dispatcherMessage.EndPointResponse, privateKey, logger);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();

                Message message;
                Result result;

                if (IsSuccessResult(dispatcherMessage, response.ReturnCode))
                    result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult), response);
                else
                {
                    message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, response.ReturnCode);

                    if (message.RsCode == (int)RsCodeType.InvalidServerResponse && !string.IsNullOrWhiteSpace(response.ReturnDescription))
                        message.FaMessage = response.ReturnDescription;

                    result = Result.Create(message, response);
                }

                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        #region Private Methods

        private async Task CalculateHeaderAsync(DispatcherMessage dispatcherMessage, IRequestManager requestManager, ILogger logger, IBackendCacheService cacheService, string token, string digest, string certificate, string body)
        {
            var extraHeaders = new Dictionary<string, object>
            {
                { "crit", new HashSet<string> { "sigT", "sigD", "b64" } },
                { "b64", true },
                { "sigT", DateTimeOffset.UtcNow.ToString("R") },
                { "sigD", new HashSet<string> { "Digest" } },
                { "alg", JwsAlgorithm.RS256 }
            };

            var signature = await GenerateJwt(cacheService, certificate, new { Digest = digest }.ToSafeJson(), true, extraHeaders: extraHeaders, detachPayload: false);

            logger.LogInformation($"code:{signature}");           

            var headersDictionary = new Dictionary<string, string>()
            {
                { MediatorConst.ContentType , MediatorConst.JsonContentType },
                { MediatorConst.Authorization, token },
                { MediatorConst.Digest , digest },
                { MediatorConst.Signature , signature }                
            };

            HeaderHelper.AddHeaders(dispatcherMessage, headersDictionary);
        }

        private static bool IsSuccessResult(DispatcherMessage dispatcherMessage, string responseCode)
        {
            var successRscodes = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.SuccessCodes).SplitString(",").ToList();
            return successRscodes.Exists(x => x.Equals(responseCode, StringComparison.OrdinalIgnoreCase));
        }

        public bool Validate(string jwsText, string payload, ILogger logger)
        {
            try
            {
                // Parse the JWT headers without validation
                var headers = JWT.Headers(jwsText);

                // 1. Check critical headers
                if (!headers.ContainsKey("crit"))
                {
                    throw new ArgumentException("crit parameter should exist in signature header");
                }

                //var criticalHeaders = ((JArray)headers["crit"]).ToObject<List<string>>();
                var requiredHeaders = new List<string>
                {
                    "sigT",
                    "sigD",
                    "b64"
                };

                foreach (var header in requiredHeaders)
                {
                    if (!headers.ContainsKey(header))
                    {
                        logger.LogError($"{header} parameter should exist in signature header");
                        throw new ArgumentException($"{header} parameter should exist in signature header");
                    }
                }

                // 2. Verify algorithm
                if (!headers.ContainsKey("alg") || (string)headers["alg"] != "RS256")
                {
                    logger.LogError("Received Header does not match alg: RS256");
                    throw new ArgumentException("Received Header does not match alg: RS256");
                }

                // 3. Get sigD and verify input map contains all items
                //var sigDArray = ((JArray)headers["sigD"]).ToObject<List<string>>();
                //var orderedMap = new Dictionary<string, string>();


                // 4. Get certificate from x5c header
                if (!headers.ContainsKey("x5c"))
                {
                    logger.LogError("certificate [x5c] parameter should exist in signature header");
                    throw new ArgumentException("certificate [x5c] parameter should exist in signature header");
                }

                var x5c = headers["x5c"].ToSafeJson().JsonDeserialize<List<string>>();
                var cert = new X509Certificate2(Base64Url.Decode(x5c[0]));

                // 5. Prepare for validation                
                logger.LogInformation($"generated jsonBody: {payload}");

                // 6. Verify the signature
                var isDetached = jwsText.Contains("..");
                string decodedPayload;

                if (isDetached)
                {
                    // For detached JWS (header..signature)
                    var parts = jwsText.Split(new[] { ".." }, StringSplitOptions.None);
                    if (parts.Length != 2)
                    {
                        throw new ArgumentException("Invalid detached JWS format");
                    }

                    var fullToken = $"{parts[0]}.{Base64Url.Encode(Encoding.UTF8.GetBytes(payload))}.{parts[1]}";
                    logger.LogInformation($"ValidString: {fullToken}");
                    decodedPayload = JWT.Decode(fullToken, cert.GetRSAPublicKey(), JwsAlgorithm.RS256);
                }
                else
                {
                    // For regular JWS
                    decodedPayload = JWT.Decode(jwsText, cert.GetRSAPublicKey(), JwsAlgorithm.RS256);
                }

                // 7. Compare the decoded payload with our generated payload
                //var decodedMap = JsonConvert.DeserializeObject<Dictionary<string, string>>(decodedPayload);
                //if (!decodedMap.OrderBy(kvp => kvp.Key)
                //               .SequenceEqual(orderedMap.OrderBy(kvp => kvp.Key)))
                //{
                //    logger.LogError("Payload content does not match");
                //    throw new ArgumentException("Payload content does not match");
                //}

                // TODO: Add additional certificate validations:
                // - Check for NonRepudiation key usage
                // - Check expiration
                // - Check certificate chain
                // - Check CN and O values

                logger.LogInformation($"SignValid");
                // 
                return true;
            }
            catch (Exception e)
            {
                logger.LogError($"Validation error: {e.Message}");
                throw new ArgumentException($"Validation error: {e.Message}", e);
            }
        }

        public async Task<string> GenerateJwt(IBackendCacheService _cacheService, string certificateFingerPrint, string payload, bool addCertificateHeader = false, Dictionary<string, object> extraHeaders = null, bool detachPayload = false)
        {
            try
            {
                var cachedCertificate = await _cacheService.GetKey<byte[]>(certificateFingerPrint);

                X509Certificate2 certificate;
                if (cachedCertificate == null)
                {
                    var certCollectionStore = new X509Store(StoreName.My, StoreLocation.LocalMachine);
                    certCollectionStore.Open(OpenFlags.ReadOnly);
                    var collection = certCollectionStore.Certificates.Find(X509FindType.FindByThumbprint, certificateFingerPrint, false);
                    if (collection.Count == 0)
                    {
                        certCollectionStore = new X509Store(StoreName.My, StoreLocation.CurrentUser);
                        certCollectionStore.Open(OpenFlags.ReadOnly);
                        certCollectionStore.Certificates.Find(X509FindType.FindByThumbprint, certificateFingerPrint, false);
                        collection = certCollectionStore.Certificates.Find(X509FindType.FindByThumbprint, certificateFingerPrint, false);

                    }

                    if (collection.Count == 0)
                        throw new Exception($"Specified certificate not found : {certificateFingerPrint}");

                    certificate = collection[0];
                    certCollectionStore.Close();
                    var cert = certificate.Export(X509ContentType.Pfx, "123");
                    await _cacheService.SetAsync(certificateFingerPrint, cert, null);
                }
                else
                    certificate = new X509Certificate2(cachedCertificate, "123");

                if (extraHeaders == null)
                    extraHeaders = new Dictionary<string, object>();

                if (addCertificateHeader)
                    extraHeaders.Add("x5c", new[] { Convert.ToBase64String(certificate.Export(X509ContentType.Cert), Base64FormattingOptions.None) });

                var options = new JwtOptions
                {
                    DetachPayload = detachPayload
                };
                var token = JWT.Encode(payload, certificate.GetRSAPrivateKey(), JwsAlgorithm.RS256, extraHeaders, options: options);
                return token;
            }
            catch (Exception ex)
            {
                throw;
            }

        }

        #endregion
    }
}
