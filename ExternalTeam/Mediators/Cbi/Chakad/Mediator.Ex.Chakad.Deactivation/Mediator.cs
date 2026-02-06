using Mediator.Ex.Chakad.Deactivation.Models;
using Mediator.Ex.Chakad.Deactivation.Shared;
using HeaderHelper = Mediator.Ex.Chakad.Deactivation.Helpers.HeaderHelper;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Linq;
using System.Net;
using Polly;
using System.Text;
using Jose;
using System.Security.Cryptography.X509Certificates;
using Mediator.Ex.Chakad.Deactivation.Helpers;

namespace Mediator.Ex.Chakad.Deactivation
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestFromSteps = dispatcherMessage.GetExtraValue<string>($"REQUEST-{dispatcherMessage.GetMediatorName()}");

                var inputRequest = string.IsNullOrWhiteSpace(inputRequestFromSteps) ?
                    dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>() :
                    inputRequestFromSteps.JsonDeserialize<InputRequest>();
                var outputRequest = OutputRequest.Set(inputRequest);

                CalculateHeaderAsync(dispatcherMessage, logger, outputRequest.ToJson());

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToJson().ConvertToBytes();
                dispatcherMessage.ContentType = DeActivationConsts.ApplicationJson;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)DeActivationRsCodes.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                Message message;
                Result result;
                var requestTraceId = string.Empty;

                if (dispatcherMessage.ResponseHeaders.TryGetValue(DeActivationConsts.RequestTraceId, out var headerTraceId))
                    requestTraceId = headerTraceId.FirstOrDefault();

                if (dispatcherMessage.IsSuccessStatusCode)
                {
                    message = await requestManager.GetResultMessageByRsCode((int)DeActivationRsCodes.SuccessResult);
                    result = Result.Set(message, requestTraceId);
                    dispatcherMessage.StatusCode = HttpStatusCode.OK;
                }
                else
                    result = await BuildFailedResult(dispatcherMessage, requestManager, requestTraceId);

                dispatcherMessage.ResponseHeaders = null;
                dispatcherMessage.EndPointResponse = result.ToJson();
                dispatcherMessage.ContentType = DeActivationConsts.ApplicationJson;
                dispatcherMessage.SetExtraValue($"RESPONSE-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse);
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)DeActivationRsCodes.UnknownError);
            }
        }

        #region PrivateMethods
        private static void CalculateHeaderAsync(DispatcherMessage dispatcherMessage, ILogger logger, string chakadReq)
        {
            var auth = $"{dispatcherMessage.ApiOptions[DeActivationConsts.Username]}:{dispatcherMessage.ApiOptions[DeActivationConsts.Password]}";

            var payload = dispatcherMessage.GetExtraValue<string>(DeActivationConsts.ChakadSignHeaderPayload);
            if (string.IsNullOrEmpty(payload))
                throw new MediatorException("Mediator.Ex.Chakad.HeaderCalculator NotFound Step", (int)DeActivationRsCodes.UnknownError);
            payload += chakadReq;
            var signature = GenerateJwt(dispatcherMessage,logger, payload, true, detachPayload: true);

            var headersDictionary = new Dictionary<string, string>()
            {
                { DeActivationConsts.Authorization, $"{DeActivationConsts.AuthorizationType} {Convert.ToBase64String(auth.ConvertToBytes())}" },
                { DeActivationConsts.XJwsSignature , signature }
            };
            HeaderHelper.AddHeaders(dispatcherMessage, headersDictionary);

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

        private async Task<Result> BuildFailedResult(DispatcherMessage dispatcherMessage, IRequestManager requestManager, string requestTraceId)
        {
            Result result;
            BaseFailedResponse response = null;
            Policy<BaseFailedResponse>
                .Handle<Exception>()
                .Fallback((cancellationToken) => response = dispatcherMessage.EndPointResponse.JsonDeserialize<FailedValidationResponse>())
                .Execute(() => response = dispatcherMessage.EndPointResponse.JsonDeserialize<FailedResponse>());

            var message = await requestManager.GetThirdPartyResultMessages(DeActivationConsts.ResourceName, response?.ErrorCode);

            switch (response)
            {
                case FailedResponse failedResponse:
                    {
                        result = Result.Set(message, requestTraceId);
                        break;
                    }
                case FailedValidationResponse failedValidation:
                    {
                        var errorMessage = await requestManager.GetResultMessageByRsCode((int)DeActivationRsCodes.WrongInputParameters);
                        var errors = CreateErrorList(failedValidation, errorMessage);
                        result = Result.Set(message, requestTraceId, errors);
                        break;
                    }
                default:
                    {
                        message = await requestManager.GetResultMessageByRsCode((int)DeActivationRsCodes.UnknownError);
                        result = Result.Set(message, requestTraceId);
                        break;
                    }
            }
            return result;
        }
        private List<ErrorItem> CreateErrorList(FailedValidationResponse failedResponse, Message errorMessage)
        {
            if (failedResponse?.ErrorMessage == null || !failedResponse.ErrorMessage.Any())
                return null;
            var errorList = failedResponse.ErrorMessage.Where(e => !e.Key.Trim().Contains(' '))?
                .Select(e =>
                new ErrorItem
                {
                    Desc = errorMessage.FaMessage,
                    Code = errorMessage.RsCode,
                    ParamName = e.Key.Split('.').LastOrDefault(),
                    ParamPath = e.Key
                })?.ToList();
            return errorList;
        }
        #endregion
    }
}
