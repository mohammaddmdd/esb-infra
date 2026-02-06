using Polly;
using System.Net;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Chakad.NonPaymentWarrantInquiry.Models;
using Mediator.Ex.Chakad.NonPaymentWarrantInquiry.Shared;
using Mediator.Ex.Chakad.NonPaymentWarrantInquiry.Helpers;
using ServiceBus.ApiGateway.Core.Business.TokenCryptography;
using System.Security.Cryptography.X509Certificates;

//ESBEX-3612
namespace Mediator.Ex.Chakad.NonPaymentWarrantInquiry
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRquest>();

                var outputRequest = OutputRequest.Create(inputRequest).ToJson();
                 CalculateHeaderReqAsync(dispatcherMessage, logger, outputRequest);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ConvertToBytes();
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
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
                var traceId = string.Empty;

                if (dispatcherMessage.ResponseHeaders.TryGetValue(MediatorConst.RequestTraceId, out var headerTraceId))
                    traceId = headerTraceId.FirstOrDefault();

                if (dispatcherMessage.IsSuccessStatusCode)
                {
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<SuccessResponse>();
                    dispatcherMessage.EndPointResponse = SuccessResult.Create(response, message, traceId).ToSafeJson();
                    dispatcherMessage.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    FailedResponseBase response = null;
                    Policy<FailedResponseBase>
                        .Handle<Exception>()
                        .Fallback((cancellationToken) => response = dispatcherMessage.EndPointResponse.JsonDeserialize<FailedValidationResponse>())
                        .Execute(() => response = dispatcherMessage.EndPointResponse.JsonDeserialize<FailedResponse>());

                    message = await requestManager.GetThirdPartyResultMessages(MediatorConst.SourceName, response.ErrorCode);
                    switch (response)
                    {
                        case FailedResponse _:
                            {
                                dispatcherMessage.EndPointResponse = UnSuccessResult.CreateFailedResult(null, null, message, traceId).ToSafeJson();
                                break;
                            }
                        case FailedValidationResponse failedValidationResponse:
                            {
                                var validationMessage = await requestManager.GetResultMessageByRsCode((int)RsCodeType.WrongInputParameters);
                                dispatcherMessage.EndPointResponse = UnSuccessResult.CreateFailedResult(failedValidationResponse, validationMessage, message, traceId).ToSafeJson();
                                break;
                            }
                        default:
                            {
                                message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.UnknownError);
                                dispatcherMessage.EndPointResponse = UnSuccessResult.CreateFailedResult(null, null, message, traceId).ToSafeJson();
                                break;
                            }
                    }
                }

                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                dispatcherMessage.ResponseHeaders = null;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        #region Private Methods

        private static void CalculateHeaderReqAsync(DispatcherMessage dispatcherMessage, ILogger logger, string pichakReq)
        {
            var payload = dispatcherMessage.GetExtraValue<string>(MediatorConst.HeaderPayload);

            if (string.IsNullOrEmpty(payload))
                throw new MediatorException("Mediator.Ex.Chakad.HeaderCalculator NotFound Step", 0);

            payload += pichakReq;

            var basicAuth = $"{dispatcherMessage.ApiOptions[MediatorConst.Username]}:{dispatcherMessage.ApiOptions[MediatorConst.Password]}";
            var signature = GenerateJwt(dispatcherMessage,logger, payload, true, detachPayload: true);

            var headerKeyValues = new Dictionary<string, string>
            {
                {MediatorConst.Authorization, $"{MediatorConst.Basic} {Convert.ToBase64String(basicAuth.ConvertToBytes())}"},
                {MediatorConst.Signature, signature}
            };

            HeadersHelper.AddOrUpdateRange(dispatcherMessage, headerKeyValues);
        }

        public static string GenerateJwt(DispatcherMessage dispatcherMessage, ILogger logger, string payload, bool addCertificateHeader = false, Dictionary<string, object> extraHeaders = null, bool detachPayload = false)
        {
            try
            {
                var chakadPfx = CommonHelpers.GetConfig(dispatcherMessage, "ChakadPfx");
                var chakadCertPass = CommonHelpers.GetConfig(dispatcherMessage, "ChakadCertPass");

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

        #endregion
    }
}
