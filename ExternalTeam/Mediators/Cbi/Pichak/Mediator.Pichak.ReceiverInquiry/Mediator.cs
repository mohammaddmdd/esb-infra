using Polly;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Mediator.Pichak.ReceiverInquiry.Models;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using EsbHeaderHelper = Mediator.Pichak.ReceiverInquiry.Helpers.HeaderHelper;
using ServiceBus.ApiGateway.Core.Business.TokenCryptography;
using System.Security.Cryptography.X509Certificates;
using Mediator.Pichak.ReceiverInquiry.Helpers;
using Jose;

//ESBEX-2705
namespace Mediator.Pichak.ReceiverInquiry
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var maxReceiverInquiryItems = dispatcherMessage.ApiOptions["PichakMaxReceiverInquiryItems"].ToSafeInt();
                await inputRequest.ValidateRequestAsync(requestManager, maxReceiverInquiryItems);
                var outputRequest = OutputRequest.Set(inputRequest).ToSafeJson();
                CalculateHeaderReqAsync(dispatcherMessage, logger, requestManager, outputRequest);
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
                var traceId = string.Empty;
                if (dispatcherMessage.ResponseHeaders.TryGetValue("requestTraceId", out var headerTraceId))
                    traceId = headerTraceId.FirstOrDefault();

                if (dispatcherMessage.IsSuccessStatusCode)
                {
                    var message = await requestManager.GetResultMessageByRsCode(1);
                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();
                    IResult result;
                    var apiKeys = dispatcherMessage.ApiOptions.TryGetValue("Ex-Pichak-ReceiverInquiry-ValidApiKeys", out var validApiKeys);

                    if (apiKeys && !string.IsNullOrWhiteSpace(validApiKeys) && validApiKeys.SplitString(",").Any(x => x == dispatcherMessage.ApiKey))
                        result = await Result.CreateSuccessWithInquiryResultCode(requestManager, message, response, traceId);
                    else
                        result = await Result.CreateSuccess(requestManager, message, response, traceId);

                    dispatcherMessage.EndPointResponse = result.ToSafeJson();
                }
                else
                {
                    IResponse response = null;
                    Policy<IResponse>
                        .Handle<Exception>()
                        .Fallback((cancellationToken) => response = dispatcherMessage.EndPointResponse.JsonDeserialize<PichackFailedValidationResponseModel>())
                        .Execute(() => response = dispatcherMessage.EndPointResponse.JsonDeserialize<PichackFailedResponseModel>());

                    switch (response)
                    {
                        case PichackFailedResponseModel failedResponse:
                            {
                                var message = await requestManager.GetThirdPartyResultMessages("Pichak", failedResponse.ErrorCode);
                                var result = Result.CreateFailed(message, traceId);
                                dispatcherMessage.EndPointResponse = result.ToSafeJson(); ;
                                break;
                            }
                        case PichackFailedValidationResponseModel failedValidationResponse:
                            {
                                var message = await requestManager.GetThirdPartyResultMessages("Pichak", failedValidationResponse.errorCode);
                                var errorMessage = await requestManager.GetResultMessageByRsCode(1038);
                                var errors = GetErrorItems(errorMessage, failedValidationResponse);
                                var result = Result.CreateFailed(message, traceId, errors);
                                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                                break;
                            }
                        default:
                            {
                                var message = await requestManager.GetResultMessageByRsCode(0);
                                var result = Result.CreateFailed(message, traceId);
                                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                                break;
                            }
                    }
                }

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

            var signature = GenerateJwt(dispatcherMessage, logger, payload, true, detachPayload: true);
            var auth = $"{dispatcherMessage.ApiOptions["PichakUserName"]}:{dispatcherMessage.ApiOptions["PichakPassword"]}";

            var headers = new Dictionary<string, string>
            {
                    { "x-jws-signature", signature },
                    { "Authorization", $"Basic {Convert.ToBase64String(auth.ConvertToBytes())}" }
            };
            EsbHeaderHelper.AddHeaders(dispatcherMessage, headers);
        }

        private static List<ErrorItem> GetErrorItems(Message errorMessage, PichackFailedValidationResponseModel response)
        {
            if (response?.errorMessage is null)
                return null;

            var errorList = response.errorMessage?
                     .Where(x => !x.Key.Trim().Contains(' '))
                     ?.Select(x => new ErrorItem
                     {
                         ParamName = x.Key.SplitString(".").LastOrDefault(),
                         Code = errorMessage.RsCode,
                         ParamPath = x.Key,
                         Desc = errorMessage.FaMessage
                     })?.ToList();
            return errorList;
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
