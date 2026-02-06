using Polly;
using System;
using System.Net;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Mediator.Pichak.BatchBouncedStatusInquiry.Models;
using Mediator.Pichak.BatchBouncedStatusInquiry.Helpers;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Options;
using System.Collections.Generic;
using Mediator.Pichak.BatchBouncedStatusInquiry.Interfaces;
using ServiceBus.ApiGateway.Core.Business.TokenCryptography;
using System.Security.Cryptography.X509Certificates;
using Jose;

namespace Mediator.Pichak.BatchBouncedStatusInquiry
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
                inputRequest.Validate(dispatcherMessage.ApiOptions["PichakBatchBouncedMaxCustomerCount"].ToSafeInt());

                var outputRequest = OutputRequest.Create(inputRequest).ToSafeJson();

                CalculateHeaderReqAsync(dispatcherMessage, logger, requestManager, outputRequest);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ConvertToBytes();
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/json";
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
                var traceId = string.Empty;

                if (dispatcherMessage.ResponseHeaders.TryGetValue("requestTraceId", out var headerTraceId))
                    traceId = headerTraceId.FirstOrDefault();

                if (dispatcherMessage.IsSuccessStatusCode)
                {
                    var message = await requestManager.GetResultMessageByRsCode(1);

                    var successResponseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();
                    dispatcherMessage.EndPointResponse = Result.CreateSuccess(message, successResponseModel, traceId).ToSafeJson();
                    dispatcherMessage.StatusCode = HttpStatusCode.OK;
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
                                var message = await requestManager.GetThirdPartyResultMessages("Pichak", failedResponse.ErrorCode);
                                dispatcherMessage.EndPointResponse = Result.CreateFailed(message, traceId).ToJson();
                                break;
                            }
                        case FailedValidationResponse failedValidationResponse:
                            {
                                var rootMessage = await requestManager.GetThirdPartyResultMessages("Pichak", failedValidationResponse.ErrorCode);
                                var errorMessage = await requestManager.GetResultMessageByRsCode(1038);
                                dispatcherMessage.EndPointResponse = Result.CreateFailed(rootMessage, errorMessage, failedValidationResponse, traceId).ToJson();
                                break;
                            }
                        default:
                            {
                                var message = await requestManager.GetResultMessageByRsCode(0);
                                dispatcherMessage.EndPointResponse = Result.CreateFailed(message, traceId).ToJson();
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


        #region Private Methods

        private static void CalculateHeaderReqAsync(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, string pichakReq)
        {
            var payload = dispatcherMessage.GetExtraValue<string>("PichakSignHeaderPayload");

            if (string.IsNullOrEmpty(payload))
                throw new MediatorException("Mediator.Pichak.HeaderCalculator NotFound Step", 0);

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

        #endregion
    }
}
