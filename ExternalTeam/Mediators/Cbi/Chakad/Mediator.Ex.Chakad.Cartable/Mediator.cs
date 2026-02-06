using Polly;
using System;
using System.Net;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Mediator.Ex.Chakad.Cartable.Models;
using Mediator.Ex.Chakad.Cartable.Shared;
using Mediator.Ex.Chakad.Cartable.Helpers;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Jose;
using System.Security.Cryptography.X509Certificates;

//ESBEX-3736
namespace Mediator.Ex.Chakad.Cartable
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var body = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Request}-{dispatcherMessage.GetMediatorName()}");
                var inputRequest = !string.IsNullOrWhiteSpace(body) ? body.JsonDeserialize<InputRequest>() : dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var outputRequest = OutputRequest.Create(inputRequest);
                var chakadRequest = outputRequest.ToSafeJson();

                await CalculateHeaders(dispatcherMessage, requestManager,logger, chakadRequest);

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                dispatcherMessage.SecondaryBodyBytes = chakadRequest.ConvertToBytes();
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
                Result result;
                var requestTraceId = string.Empty;

                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("ChakadResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                if (dispatcherMessage.ResponseHeaders.TryGetValue(MediatorConst.RequestTraceId, out var headerTraceId))
                    requestTraceId = headerTraceId.FirstOrDefault();

                if (dispatcherMessage.IsSuccessStatusCode)
                {
                    var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<List<Response>>();
                    if (response != null && response.Any())
                    {
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                        result = Result.CreateSuccess(message, response, requestTraceId);
                        dispatcherMessage.StatusCode = HttpStatusCode.OK;
                    }
                    else
                    {
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.RecordNotFoundGeneral);
                        result = Result.CreateUnSuccess(message, requestTraceId);
                    }
                }
                else
                    result = await GenerateUnsuccessResult(dispatcherMessage, requestManager, requestTraceId);

                dispatcherMessage.ResponseHeaders = null;
                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.SetExtraValue($"{MediatorConst.Response}-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse);
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }


        #region PRIVATE METHODS       

        private static async Task CalculateHeaders(DispatcherMessage dispatcherMessage, IRequestManager requestManager, ILogger logger, string chakadRequest)
        {
            var signature = GetSignature(dispatcherMessage, logger, chakadRequest);
            var auth = $"{dispatcherMessage.ApiOptions[MediatorConst.ChakadUserName]}:{dispatcherMessage.ApiOptions[MediatorConst.ChakadPassword]}";

            var headersDictionary = new Dictionary<string, string>()
            {
                { MediatorConst.Authorization, $"{MediatorConst.Basic} {Convert.ToBase64String(auth.ConvertToBytes())}" },
                { MediatorConst.JwsSignature, signature },
            };
            HeadersHelper.AddHeaders(dispatcherMessage, headersDictionary);
        }

        private static string GetSignature(DispatcherMessage dispatcherMessage, ILogger logger, string chakadRequest)
        {
            var payload = dispatcherMessage.GetExtraValue<string>(MediatorConst.Payload);
            if (string.IsNullOrEmpty(payload))
                throw new MediatorException("Mediator.Ex.Chakad.HeaderCalculator NotFound Step", (int)RsCodeType.UnknownError);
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

        private async Task<Result> GenerateUnsuccessResult(DispatcherMessage dispatcherMessage, IRequestManager requestManager, string requestTraceId)
        {
            Result result;
            BaseUnsuccessResponse response = null;
            Policy<BaseUnsuccessResponse>
                .Handle<Exception>()
                .Fallback((cancellationToken) => response = dispatcherMessage.EndPointResponse.JsonDeserialize<UnsuccessValidationResponse>())
                .Execute(() => response = dispatcherMessage.EndPointResponse.JsonDeserialize<UnsuccessResponse>());

            var message = await requestManager.GetThirdPartyResultMessages(MediatorConst.SourceName, response?.ErrorCode);

            switch (response)
            {
                case UnsuccessResponse failedResponse:
                    {
                        result = Result.CreateUnSuccess(message, requestTraceId);
                        break;
                    }
                case UnsuccessValidationResponse unsuccessValidation:
                    {
                        var errorMessage = await requestManager.GetResultMessageByRsCode((int)RsCodeType.WrongInputParameters);
                        var errors = GenerateError(unsuccessValidation, errorMessage);
                        result = Result.CreateUnSuccess(message, requestTraceId, errors);
                        break;
                    }
                default:
                    {
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.UnknownError);
                        result = Result.CreateUnSuccess(message, requestTraceId);
                        break;
                    }
            }
            return result;
        }

        private List<ErrorItem> GenerateError(UnsuccessValidationResponse unsuccessResponse, Message errorMessage)
        {
            if (unsuccessResponse == null || unsuccessResponse.ErrorMessage == null || !unsuccessResponse.ErrorMessage.Any())
                return null;

            var errorList = unsuccessResponse.ErrorMessage.Where(e => !e.Key.Trim().Contains(' '))?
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
