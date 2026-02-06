using Jose;
using Mediator.Ex.Chakad.DigitalCheckBookRequest.Helpers;
using Mediator.Ex.Chakad.DigitalCheckBookRequest.Models;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Linq;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;

namespace Mediator.Ex.Chakad.DigitalCheckBookRequest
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

                inputRequest.Validate();

                //var tbs = OutputRequest.CreateTBS(inputRequest);
                var outputRequest = OutputRequest.Set(inputRequest).ToJson();
                CalculateHeaderReqAsync(dispatcherMessage, logger, outputRequest);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ConvertToBytes();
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
                Message message;
                string endPointResponse;

                var requestTraceId = string.Empty;
                if (dispatcherMessage.ResponseHeaders.TryGetValue("requestTraceId", out var headerTraceId))
                    requestTraceId = headerTraceId.FirstOrDefault();

                if (dispatcherMessage.IsSuccessStatusCode)
                {
                    message = await requestManager.GetResultMessageByRsCode(1);
                    endPointResponse = Result.CreateResponse(message, requestTraceId).ToJson();
                    dispatcherMessage.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    FailedResponse response = null;
                    Policy<FailedResponse>
                        .Handle<Exception>()
                        .Fallback((cancellationToken) => response = dispatcherMessage.EndPointResponse.JsonDeserialize<ChakadFailedValidationResponseModel>())
                        .Execute(() => response = dispatcherMessage.EndPointResponse.JsonDeserialize<ChakadFailedResponseModel>());

                    message = await requestManager.GetThirdPartyResultMessages("Chakad", response.ErrorCode);

                    switch (response)
                    {
                        case ChakadFailedResponseModel failedResponse:
                            {
                                endPointResponse = Result.CreateResponse(message, requestTraceId).ToJson();
                                break;
                            }
                        case ChakadFailedValidationResponseModel failedValidationResponse:
                            {
                                var validationMessage = await requestManager.GetResultMessageByRsCode(1038);
                                endPointResponse = Result.CreateFailedResponse(failedValidationResponse, validationMessage, message, requestTraceId).ToJson();
                                break;
                            }
                        default:
                            {
                                message = await requestManager.GetResultMessageByRsCode(0);
                                endPointResponse = Result.CreateResponse(message, requestTraceId).ToJson();
                                break;
                            }
                    }
                }
                dispatcherMessage.EndPointResponse = endPointResponse;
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

        private static void CalculateHeaderReqAsync(DispatcherMessage dispatcherMessage, ILogger logger, string chakadReq)
        {
            var payload = dispatcherMessage.GetExtraValue<string>("ChakadSignHeaderPayload");
            if (string.IsNullOrEmpty(payload))
                throw new MediatorException("Mediator.Ex.Chakad.HeaderCalculator NotFound Step", 0);
            payload += chakadReq;

            CalculateSignHeaderAsync(dispatcherMessage, logger, payload);
            CalculateAuthHeader(dispatcherMessage);
        }

        private static void CalculateSignHeaderAsync(DispatcherMessage dispatcherMessage, ILogger logger, string payload)
        {
            var signature = GenerateJwt(dispatcherMessage, logger, payload, true, detachPayload: true);

            if (!dispatcherMessage.RequestHeaders.ContainsKey("x-jws-signature"))
                dispatcherMessage.RequestHeaders.Add("x-jws-signature", new[] { signature });
            else
                dispatcherMessage.RequestHeaders["x-jws-signature"] = new[] { signature };
        }

        public static string GenerateJwt(DispatcherMessage dispatcherMessage, ILogger logger, string payload, bool addCertificateHeader = false, Dictionary<string, object> extraHeaders = null, bool detachPayload = false)
        {
            try
            {
                var chakadPfx = CommonHelper.GetConfig(dispatcherMessage, "ChakadPfx");
                var chakadCertPass = CommonHelper.GetConfig(dispatcherMessage, "ChakadCertPass");

                var rawPfx = Convert.FromBase64String(chakadPfx);
                var certificate = new X509Certificate2(
                    rawPfx,
                    chakadCertPass,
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

        private static void CalculateAuthHeader(DispatcherMessage dispatcherMessage)
        {
            var auth = $"{dispatcherMessage.ApiOptions["ChakadUserName"]}:{dispatcherMessage.ApiOptions["ChakadPassword"]}";
            if (!dispatcherMessage.RequestHeaders.ContainsKey("Authorization"))
                dispatcherMessage.RequestHeaders.Add("Authorization", new[] { $"Basic {Convert.ToBase64String(auth.ConvertToBytes())}" });
            else
                dispatcherMessage.RequestHeaders["Authorization"] = new[] { $"Basic {Convert.ToBase64String(auth.ConvertToBytes())}" };
        }
        #endregion

    }
}
