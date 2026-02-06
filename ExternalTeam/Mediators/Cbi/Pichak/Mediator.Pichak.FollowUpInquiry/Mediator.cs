using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Mediator.Pichak.FollowUpInquiry.Helpers;
using Mediator.Pichak.FollowUpInquiry.Models;
using Mediator.Pichak.FollowUpInquiry.Shared;
using Microsoft.Extensions.Logging;
using System.Net;
using Polly;
using System.Security.Cryptography.X509Certificates;
using Jose;
using Mediator.Pichak.FollowUpInquiry.Models.SubModels;

namespace Mediator.Pichak.FollowUpInquiry
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();              

                var pichakRequest = OutputRequest.Create(inputRequest).ToJson();

                CalculateHeaderReqAsync(dispatcherMessage,logger, requestManager, pichakRequest);

                dispatcherMessage.SecondaryBodyBytes = pichakRequest.ConvertToBytes();
                dispatcherMessage.ContentType = MediatorConst.JsonContent;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
            }
            catch (MediatorException ex)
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
                if (dispatcherMessage.ResponseHeaders.TryGetValue(MediatorConst.RequestTraceId, out var headerTraceId))
                    traceId = headerTraceId.FirstOrDefault();

                if (dispatcherMessage.IsSuccessStatusCode)
                {
                     message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                    var successResponseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<SuccessResponse>();
                    if (successResponseModel.ResultType.HasValue && successResponseModel.ResultType == 1 && !string.IsNullOrWhiteSpace(successResponseModel.Result))
                    {
                        var errorResponse = successResponseModel.Result.JsonDeserialize<Error>() ?? throw new MediatorException("ErrorResponseIsNull", (int)RsCodeType.UnknownError);
                        var errorMapping = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, errorResponse.ErrorCode);
                        var errorResult = Error.Set(errorMapping.RsCode.ToSafeString(), errorMapping.FaMessage);
                        successResponseModel.Result = errorResult.ToSafeJson();
                    }
                    endPointResponse = Result.CreateSuccess(message, successResponseModel, traceId).ToSafeJson();
                    dispatcherMessage.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    FailedResponseBase response = null;
                    Policy<FailedResponseBase>
                        .Handle<Exception>()
                        .Fallback((cancellationToken) => response = dispatcherMessage.EndPointResponse.JsonDeserialize<FailedValidationResponse>())
                        .Execute(() => response = dispatcherMessage.EndPointResponse.JsonDeserialize<FailedResponse>());

                    switch (response)
                    {
                        case FailedResponse failedResponse:
                            {
                                 message = await requestManager.GetThirdPartyResultMessages(MediatorConst.SourceName, failedResponse.ErrorCode);
                                endPointResponse = Result.CreateFailed(message, traceId).ToJson();
                                break;
                            }
                        case FailedValidationResponse failedValidationResponse:
                            {
                                var rootMessage = await requestManager.GetThirdPartyResultMessages(MediatorConst.SourceName, failedValidationResponse.ErrorCode);
                                var errorMessage = await requestManager.GetResultMessageByRsCode((int)RsCodeType.WrongInputParameters);
                                endPointResponse = Result.CreateFailed(rootMessage, errorMessage, failedValidationResponse, traceId).ToJson();
                                break;
                            }
                        default:
                            {
                                 message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.UnknownError);
                                endPointResponse = Result.CreateFailed(message, traceId).ToJson();
                                break;
                            }
                    }
                }

                dispatcherMessage.EndPointResponse = endPointResponse;
                dispatcherMessage.ContentType = MediatorConst.JsonContent;
                dispatcherMessage.ResponseHeaders = null;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        #region PrivateMethods

        private static void CalculateHeaderReqAsync(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, string pichakReq)
        {
            var payload = dispatcherMessage.GetExtraValue<string>(MediatorConst.Payload);

            if (string.IsNullOrEmpty(payload))
                throw new MediatorException("Mediator.Pichak.HeaderCalculator NotFound Step", (int)RsCodeType.UnknownError);

            payload += pichakReq;

            var basicAuth = $"{MediatorConst.PichakUserName}:{MediatorConst.PichakPassword}";
            var signature = GenerateJwt(dispatcherMessage, logger, payload, true, detachPayload: true);

            var headerKeyValues = new Dictionary<string, string>
            {
                {MediatorConst.Authorization, $"{MediatorConst.Basic} {Convert.ToBase64String(basicAuth.ConvertToBytes())}"},
                {MediatorConst.JwsSignature, signature}
            };

            HeadersHelper.AddOrUpdateRange(dispatcherMessage, headerKeyValues);
        }

        public static string GenerateJwt(DispatcherMessage dispatcherMessage, ILogger logger, string payload, bool addCertificateHeader = false, Dictionary<string, object> extraHeaders = null, bool detachPayload = false)
        {
            try
            {
                var pichakPfx = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.PichakPfx);
                var pichakCertPass = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.PichakCertPass);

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
                    extraHeaders.Add(MediatorConst.x5c, new[] { certificateString });

                var options = new JwtOptions
                {
                    DetachPayload = detachPayload
                };

                var token = JWT.Encode(payload, certificate.GetRSAPrivateKey(), JwsAlgorithm.RS256, extraHeaders, options: options);

                return token;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, MediatorConst.GenerateJwtExc);
                throw;
            }
        }


        #endregion
    }
}
