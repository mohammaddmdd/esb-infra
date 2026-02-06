using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Options;
using Polly;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.Pichak.CancelCheque.Models;
using ServiceBus.ApiGateway.Core.Business.TokenCryptography;
using System.Security.Cryptography.X509Certificates;
using Mediator.Pichak.CancelCheque.Helpers;
using Jose;

namespace Mediator.Pichak.CancelCheque
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var body = dispatcherMessage.GetExtraValue<string>($"REQUEST-{dispatcherMessage.GetMediatorName()}");

                if (string.IsNullOrEmpty(body))
                    body = dispatcherMessage.BodyBytes.ConvertToString();

                var inputRequest = body.JsonDeserialize<InputRequest>();
                inputRequest.ValidateRequest();

                var outputRequest = OutputRequest.Create(inputRequest).ToJson();
                CalculateHeaderReqAsync(dispatcherMessage, logger, requestManager, outputRequest);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ConvertToBytes();
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
            }
            catch (MediatorException ex)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                Message message;
                var requestTraceId = string.Empty;

                if (dispatcherMessage.ResponseHeaders.TryGetValue("requestTraceId", out var headerTraceId))
                    requestTraceId = headerTraceId.FirstOrDefault();

                if (dispatcherMessage.IsSuccessStatusCode)
                {
                    dispatcherMessage.StatusCode = HttpStatusCode.OK;
                    message = await requestManager.GetResultMessageByRsCode(1);
                    dispatcherMessage.EndPointResponse = Result.CreateResponse(message, requestTraceId).ToJson();
                }
                else
                {
                    IResponse response = null;
                    Policy<IResponse>
                        .Handle<Exception>()
                        .Fallback((cancellationToken) => response = dispatcherMessage.EndPointResponse.JsonDeserialize<FailedValidationResponse>())
                        .Execute(() => response = dispatcherMessage.EndPointResponse.JsonDeserialize<FailedResponse>());

                    switch (response)
                    {
                        case FailedResponse failedResponse:
                            {
                                message = await requestManager.GetThirdPartyResultMessages("Pichak", failedResponse.errorCode);
                                dispatcherMessage.EndPointResponse = Result.CreateResponse(message, requestTraceId).ToJson();
                                break;
                            }
                        case FailedValidationResponse failedValidationResponse:
                            {
                                message = await requestManager.GetResultMessageByRsCode(1038);
                                var rootMessage = await requestManager.GetThirdPartyResultMessages("Pichak", failedValidationResponse.errorCode);
                                dispatcherMessage.EndPointResponse = Result.CreateFailedResponse(failedValidationResponse, message, rootMessage, requestTraceId).ToJson();
                                break;
                            }
                        default:
                            {
                                message = await requestManager.GetResultMessageByRsCode(0);
                                dispatcherMessage.EndPointResponse = Result.CreateResponse(message, requestTraceId).ToJson();
                                break;
                            }
                    }
                }
                dispatcherMessage.SetExtraValue($"RESPONSE-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse);
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.ResponseHeaders = null;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }


        #region PrivateMethods      

        private void CalculateHeaderReqAsync(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, string pichakReq)
        {
            var payload = dispatcherMessage.GetExtraValue<string>("PichakSignHeaderPayload");
            if (string.IsNullOrEmpty(payload))
                throw new MediatorException("Mediator.Pichak.HeaderCalculator NotFound Step", 0);
            payload += pichakReq;

            CalculateSignHeaderAsync(dispatcherMessage, logger, requestManager, payload);
            CalculateAuthHeader(dispatcherMessage);
        }

        private void CalculateSignHeaderAsync(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, string payload)
        {
            var signature = GenerateJwt(dispatcherMessage, logger, payload, true, detachPayload: true);

            if (!dispatcherMessage.RequestHeaders.ContainsKey("x-jws-signature"))
                dispatcherMessage.RequestHeaders.Add("x-jws-signature", new[] { signature });
            else
                dispatcherMessage.RequestHeaders["x-jws-signature"] = new[] { signature };
        }

        private void CalculateAuthHeader(DispatcherMessage dispatcherMessage)
        {
            var auth = $"{dispatcherMessage.ApiOptions["PichakUserName"]}:{dispatcherMessage.ApiOptions["PichakPassword"]}";
            if (!dispatcherMessage.RequestHeaders.ContainsKey("Authorization"))
                dispatcherMessage.RequestHeaders.Add("Authorization", new[] { $"Basic {Convert.ToBase64String(auth.ConvertToBytes())}" });
            else
                dispatcherMessage.RequestHeaders["Authorization"] = new[] { $"Basic {Convert.ToBase64String(auth.ConvertToBytes())}" };
        }

        public static string GenerateJwt(DispatcherMessage dispatcherMessage, ILogger logger, string payload, bool addCertificateHeader = false, Dictionary<string, object> extraHeaders = null, bool detachPayload = false)
        {
            try
            {
                var pichakPfx = CommonHelper.GetConfig(dispatcherMessage, "PichakPfx");
                var pichakCertPass = CommonHelper.GetConfig(dispatcherMessage, "PichakCertPass");

                byte[] rawPfx = Convert.FromBase64String(pichakPfx);
                var certificate = new X509Certificate2(
                    rawPfx,
                    pichakCertPass,
                    X509KeyStorageFlags.Exportable
                );

                var certificateString = Convert.ToBase64String(certificate.Export(X509ContentType.Cert), Base64FormattingOptions.None);

                if (extraHeaders == null)
                    extraHeaders = new Dictionary<string, object>();

                if (addCertificateHeader)
                    extraHeaders.Add("x5c", new[] { certificateString });

                var options = new JwtOptions
                {
                    DetachPayload = detachPayload
                };

                var token = JWT.Encode(payload, certificate.GetRSAPrivateKey(), JwsAlgorithm.RS256, extraHeaders, options: options);

                return token;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "GenerateJwtExc");
                throw;
            }
        }

        #endregion
    }
}
