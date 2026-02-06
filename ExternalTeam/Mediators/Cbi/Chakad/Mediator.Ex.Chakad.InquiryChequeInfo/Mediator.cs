using Polly;
using System;
using System.Net;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Mediator.Ex.Chakad.InquiryChequeInfo.Models;
using Mediator.Ex.Chakad.InquiryChequeInfo.Shared;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Mediator.Ex.Chakad.InquiryChequeInfo.Helpers;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Jose;
using System.Security.Cryptography.X509Certificates;

namespace Mediator.Ex.Chakad.InquiryChequeInfo
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var outputRequest = OutputRequest.Create(inputRequest).ToJson();

                 CalculateHeaders(dispatcherMessage, logger, outputRequest);

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.SecondaryBodyBytes = outputRequest.ConvertToBytes();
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
                BaseResult result;
                var requestTraceId = string.Empty;

                if (dispatcherMessage.ResponseHeaders.TryGetValue("requestTraceId", out var headerTraceId))
                    requestTraceId = headerTraceId.FirstOrDefault();

                if (dispatcherMessage.StatusCode == HttpStatusCode.OK)
                {
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                    var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                    if (response == null)
                        throw new MediatorException("Response is Null", (int)RsCodeType.UnknownError);
                    result = ResultSuccess.Create(message, response, requestTraceId);
                }
                else
                    result = await GenerateUnsuccessResult(dispatcherMessage, requestManager, requestTraceId);

                dispatcherMessage.ResponseHeaders = null;
                dispatcherMessage.EndPointResponse = result.ToJson();
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        #region PRIVATE METHODS       

        private async Task<BaseResult> GenerateUnsuccessResult(DispatcherMessage dispatcherMessage, IRequestManager requestManager, string requestTraceId)
        {
            BaseResult result;
            FailedResponse response = null;
            Policy<FailedResponse>
                .Handle<Exception>()
                .Fallback((cancellationToken) => response = dispatcherMessage.EndPointResponse.JsonDeserialize<ChakadFailedResponse>())
                .Execute(() => response = dispatcherMessage.EndPointResponse.JsonDeserialize<ChakadFailedValidationResponse>());

            var message = await requestManager.GetThirdPartyResultMessages("Chakad", response?.ErrorCode);

            switch (response)
            {
                case ChakadFailedResponse failedResponse:
                    {
                        result = ResultFailed.Create(message, requestTraceId, null);
                        break;
                    }
                case ChakadFailedValidationResponse unsuccessValidation:
                    {
                        var errorMessage = await requestManager.GetResultMessageByRsCode((int)RsCodeType.WrongInputParameters);
                        var errors = GenerateError(unsuccessValidation, errorMessage);
                        result = ResultFailed.Create(message, requestTraceId, errors);
                        break;
                    }
                default:
                    {
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.UnknownError);
                        result = ResultFailed.Create(message, requestTraceId, null);
                        break;
                    }
            }
            return result;
        }

        private List<ErrorItem> GenerateError(ChakadFailedValidationResponse unsuccessResponse, Message errorMessage)
        {
            if (unsuccessResponse == null || !unsuccessResponse.ErrorMessage.Any())
                return null;
            var errorList = unsuccessResponse.ErrorMessage?.Where(e => !e.Key.Trim().Contains(' '))?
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

        private static void CalculateHeaders(DispatcherMessage dispatcherMessage, ILogger logger, string chakadRequest)
        {
            var signature =  GetSignature(dispatcherMessage, logger, chakadRequest);
            var auth = $"{dispatcherMessage.ApiOptions["ChakadUserName"]}:{dispatcherMessage.ApiOptions["ChakadPassword"]}";

            var headersDictionary = new Dictionary<string, string>()
            {
                { "Authorization", $"Basic {Convert.ToBase64String(auth.ConvertToBytes())}" },
                { "x-jws-signature", signature },
            };
            HeadersHelper.AddHeaders(dispatcherMessage, headersDictionary);
        }

        private static string GetSignature(DispatcherMessage dispatcherMessage, ILogger logger, string chakadRequest)
        {
            var payload = dispatcherMessage.GetExtraValue<string>("ChakadSignHeaderPayload");
            if (string.IsNullOrEmpty(payload))
                throw new MediatorException("Mediator.Ex.Chakad.HeaderCalculator NotFound Step", 0);
            payload += chakadRequest;

            var signature = GenerateJwt(dispatcherMessage,logger, payload, true, detachPayload: true);
            return signature;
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

        #endregion
    }
}
