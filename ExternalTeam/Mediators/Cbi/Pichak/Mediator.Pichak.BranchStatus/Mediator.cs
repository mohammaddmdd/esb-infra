using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Options;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Models;
using Polly;
using System.Collections.Generic;
using System.Net;
using ServiceBus.ApiGateway.Core.Business.TokenCryptography;
using System.Security.Cryptography.X509Certificates;
using Mediator.Pichak.BranchStatus.Helpers;
using Jose;

namespace Mediator.Pichak.BranchStatus
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            { 
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                var pichakRequest = requestModel.SetPichakRequest().ToJson();
               
                CalculateHeaderReqAsync(dispatcherMessage,logger, requestManager, pichakRequest);
               
                dispatcherMessage.SecondaryBodyBytes = pichakRequest.ConvertToBytes();
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
            }
            catch (MediatorException)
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
                string endPointResponse;

                var traceId = string.Empty;
                if (dispatcherMessage.ResponseHeaders.TryGetValue("requestTraceId", out var headerTraceId))
                    traceId = headerTraceId.FirstOrDefault();

                if (dispatcherMessage.IsSuccessStatusCode)
                {
                    message = await requestManager.GetResultMessageByRsCode(1);
                    endPointResponse = ResultModel.CreateResponse(message, traceId).ToJson();
                    dispatcherMessage.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    FailedResponse response = null;
                    Policy<FailedResponse>
                        .Handle<Exception>()
                        .Fallback((cancellationToken) => response = dispatcherMessage.EndPointResponse.JsonDeserialize<PichackFailedValidationResponseModel>())
                        .Execute(() => response = dispatcherMessage.EndPointResponse.JsonDeserialize<PichackFailedResponseModel>());

                    message = await requestManager.GetThirdPartyResultMessages("Pichak", response.ErrorCode);

                    switch (response)
                    {
                        case PichackFailedResponseModel failedResponse:
                            {
                                endPointResponse = ResultModel.CreateResponse(message, traceId).ToJson();
                                break;
                            }
                        case PichackFailedValidationResponseModel failedValidationResponse:
                            {
                                var validationMessage = await requestManager.GetResultMessageByRsCode(1038);
                                endPointResponse = ResultModel.CreateFailedResponse(failedValidationResponse, validationMessage, message, traceId).ToJson();
                                break;
                            }
                        default:
                            {
                                message = await requestManager.GetResultMessageByRsCode(0);
                                endPointResponse = ResultModel.CreateResponse(message, traceId).ToJson();
                                break;
                            }
                    }                   
                }

                dispatcherMessage.EndPointResponse = endPointResponse;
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

        private static void CalculateHeaderReqAsync(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, string pichakReq)
        {
            var payload = dispatcherMessage.GetExtraValue<string>("PichakSignHeaderPayload");
            if (string.IsNullOrEmpty(payload))
                throw new MediatorException("Mediator.Pichak.HeaderCalculator NotFound Step", 0);
            payload += pichakReq;

            CalculateSignHeaderAsync(dispatcherMessage,logger, requestManager, payload);
            CalculateAuthHeader(dispatcherMessage);
        }

        private static void CalculateSignHeaderAsync(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, string payload)
        {            
            var signature = GenerateJwt(dispatcherMessage, logger, payload, true, detachPayload: true);

            if (!dispatcherMessage.RequestHeaders.ContainsKey("x-jws-signature"))
                dispatcherMessage.RequestHeaders.Add("x-jws-signature", new[] { signature });
            else
                dispatcherMessage.RequestHeaders["x-jws-signature"] = new[] { signature };
        }

        private static void CalculateAuthHeader(DispatcherMessage dispatcherMessage)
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
