using Jose;
using Polly;
using System;
using System.Net;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Mediator.Pichak.IssueCheque.Models;
using Mediator.Pichak.IssueCheque.Shared;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TokenCryptography;
using System.Security.Cryptography.X509Certificates;
using Mediator.Pichak.IssueCheque.Helpers;

namespace Mediator.Pichak.IssueCheque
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

                var outputRequest = OutputRequest.Create(inputRequest).ToJson();
                CalculateHeaderReqAsync(dispatcherMessage, logger, requestManager, outputRequest);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ConvertToBytes();
                dispatcherMessage.ContentType = PichakConst.ContentType;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)ResultCodeType.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                Message message;
                var traceId = string.Empty;

                if (dispatcherMessage.ResponseHeaders.TryGetValue(PichakConst.RequestTraceId, out var headerTraceId))
                    traceId = headerTraceId.FirstOrDefault();

                if (dispatcherMessage.IsSuccessStatusCode)
                {
                    message = await requestManager.GetResultMessageByRsCode((int)ResultCodeType.SuccessResult);
                    dispatcherMessage.EndPointResponse = Result.CreateResponse(message, traceId).ToSafeJson();
                    dispatcherMessage.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    BaseFailedResponse response = null;
                    Policy<BaseFailedResponse>
                        .Handle<Exception>()
                        .Fallback((cancellationToken) => response = dispatcherMessage.EndPointResponse.JsonDeserialize<FailedValidationResponse>())
                        .Execute(() => response = dispatcherMessage.EndPointResponse.JsonDeserialize<FailedResponse>());

                    message = await requestManager.GetThirdPartyResultMessages(PichakConst.SourceName, response.ErrorCode);
                    switch (response)
                    {
                        case FailedResponse failedResponse:
                            {
                                dispatcherMessage.EndPointResponse = Result.CreateResponse(message, traceId).ToSafeJson();
                                break;
                            }
                        case FailedValidationResponse failedValidationResponse:
                            {
                                var validationMessage = await requestManager.GetResultMessageByRsCode(1038);
                                dispatcherMessage.EndPointResponse = Result.CreateFailedResponse(failedValidationResponse, validationMessage, message, traceId).ToSafeJson();
                                break;
                            }
                        default:
                            {
                                message = await requestManager.GetResultMessageByRsCode(0);
                                dispatcherMessage.EndPointResponse = Result.CreateResponse(message, traceId).ToSafeJson();
                                break;
                            }
                    }
                }

                dispatcherMessage.SetExtraValue($"RESPONSE-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse);
                dispatcherMessage.ContentType = PichakConst.ContentType;
                dispatcherMessage.ResponseHeaders = null;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)ResultCodeType.UnknownError);
            }
        }

        #region PrivateMethods       

        private void CalculateHeaderReqAsync(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, string pichakReq)
        {
            var payload = dispatcherMessage.GetExtraValue<string>(PichakConst.SignHeaderPayload);
            if (string.IsNullOrEmpty(payload))
                throw new MediatorException("Mediator.Pichak.HeaderCalculator NotFound Step", 0);
            payload += pichakReq;

            CalculateSignHeaderAsync(dispatcherMessage, logger, requestManager, payload);
            CalculateAuthHeader(dispatcherMessage);
        }

        private void CalculateSignHeaderAsync(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, string payload)
        {
            var signature = GenerateJwt(dispatcherMessage, logger, payload, true, detachPayload: true);

            if (!dispatcherMessage.RequestHeaders.ContainsKey(PichakConst.JWSSignature))
                dispatcherMessage.RequestHeaders.Add(PichakConst.JWSSignature, new[] { signature });
            else
                dispatcherMessage.RequestHeaders[PichakConst.JWSSignature] = new[] { signature };
        }

        private void CalculateAuthHeader(DispatcherMessage dispatcherMessage)
        {
            var auth = $"{dispatcherMessage.ApiOptions[PichakConst.Username]}:{dispatcherMessage.ApiOptions[PichakConst.Password]}";
            if (!dispatcherMessage.RequestHeaders.ContainsKey(PichakConst.Authorization))
                dispatcherMessage.RequestHeaders.Add(PichakConst.Authorization, new[] { $"Basic {Convert.ToBase64String(auth.ConvertToBytes())}" });
            else
                dispatcherMessage.RequestHeaders[PichakConst.Authorization] = new[] { $"Basic {Convert.ToBase64String(auth.ConvertToBytes())}" };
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
