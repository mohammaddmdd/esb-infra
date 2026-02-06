using Polly;
using System;
using System.Net;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Mediator.Pichak.ChequeRefund.Shares;
using Mediator.Pichak.ChequeRefund.Models;
using Mediator.Pichak.ChequeRefund.Helpers;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Pichak.ChequeRefund.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.TokenCryptography;
using System.Security.Cryptography.X509Certificates;
using Jose;

//ESBEX-2580
namespace Mediator.Pichak.ChequeRefund
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                inputRequest.Validate();
                var outputRequest = OutputRequest.Create(inputRequest);
                var pichakRequest = outputRequest.ToSafeJson();
                CalculateHeaderReqAsync(dispatcherMessage, logger, requestManager, pichakRequest);

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                dispatcherMessage.SecondaryBodyBytes = pichakRequest.ConvertToBytes();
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
                Message message;
                string endPointResponse;
                var traceId = string.Empty;
                if (dispatcherMessage.ResponseHeaders.TryGetValue("requestTraceId", out var headerTraceId))
                    traceId = headerTraceId.FirstOrDefault();

                if (dispatcherMessage.IsSuccessStatusCode)
                {
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                    dispatcherMessage.StatusCode = HttpStatusCode.OK;
                    endPointResponse = Result.Create(message, traceId).ToJson();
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
                                endPointResponse = Result.Create(message, traceId).ToJson();
                                break;
                            }
                        case PichackFailedValidationResponseModel failedValidationResponse:
                            {
                                var validationMessage = await requestManager.GetResultMessageByRsCode((int)RsCodeType.WrongInputParameters);
                                endPointResponse = Result.CreateFailedResponse(failedValidationResponse, validationMessage, message, traceId).ToJson();
                                break;
                            }
                        default:
                            {
                                message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.UnknownError);
                                endPointResponse = Result.Create(message, traceId).ToJson();
                                break;
                            }
                    }
                }

                dispatcherMessage.EndPointResponse = endPointResponse;
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                dispatcherMessage.ResponseHeaders = null;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        private static void CalculateHeaderReqAsync(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, string pichakReq)
        {
            var payload = dispatcherMessage.GetExtraValue<string>("PichakSignHeaderPayload");

            if (string.IsNullOrEmpty(payload))
                throw new MediatorException("Mediator.Pichak.HeaderCalculator NotFound Step", (int)RsCodeType.UnknownError);

            payload += pichakReq;

            var basicAuth = $"{dispatcherMessage.ApiOptions["PichakUserName"]}:{dispatcherMessage.ApiOptions["PichakPassword"]}";

            var signature = GenerateJwt(dispatcherMessage, logger, payload, true, detachPayload: true);

            var headerKeyValues = new Dictionary<string, string>
            {
                {"Authorization", $"Basic {Convert.ToBase64String(basicAuth.ConvertToBytes())}"},
                {"x-jws-signature", signature}
            };

            HeadersHelper.AddOrUpdateRange(dispatcherMessage, headerKeyValues);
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
    }
}
