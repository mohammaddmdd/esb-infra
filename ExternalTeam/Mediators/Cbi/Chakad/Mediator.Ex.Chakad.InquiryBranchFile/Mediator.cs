using Polly;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Ex.Chakad.InquiryBranchFile.Shared;
using Mediator.Ex.Chakad.InquiryBranchFile.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Ex.Chakad.InquiryBranchFile.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Chakad.InquiryBranchFile.Models.Results;
using Mediator.Ex.Chakad.InquiryBranchFile.Models.Responses;
using Jose;
using System.Security.Cryptography.X509Certificates;

namespace Mediator.Ex.Chakad.InquiryBranchFile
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
                var outputRequest = OutputRequest.Create(inputRequest).ToSafeJson();
                 CalculateHeaderReqAsync(dispatcherMessage, logger, outputRequest);
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = InquiryBranchFileConsts.JsonContentType;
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
                var traceId = string.Empty;

                if (dispatcherMessage.ResponseHeaders.TryGetValue(InquiryBranchFileConsts.RequestTraceId, out var headerTraceId))
                    traceId = headerTraceId.FirstOrDefault();
                Result result;
                if (dispatcherMessage.IsSuccessStatusCode)
                {
                    var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);

                    var successResponse = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();
                    result = Result.CreateSuccess(successResponse, message, traceId);

                }
                else
                {
                    var (response, errorItems) = await GetEndPointFailedResponse(dispatcherMessage, requestManager);
                    var message = await requestManager.GetThirdPartyResultMessages(InquiryBranchFileConsts.SourceName, response.ErrorCode);
                    result = Result.CreateUnsuccess(message, traceId, errorItems);
                }
                dispatcherMessage.ResponseHeaders = null;
                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = InquiryBranchFileConsts.JsonContentType;
                dispatcherMessage.SetExtraValue($"RESPONSE-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse);
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        #region Private Methods



        private async Task<(FailedResponse response, List<ErrorItem> errorItems)> GetEndPointFailedResponse(DispatcherMessage dispatcherMessage, IRequestManager requestManager)
        {

            FailedResponse response = null;

            Policy<FailedResponse>
                .Handle<Exception>()
                .Fallback((cancellationToken) => response = dispatcherMessage.EndPointResponse.JsonDeserialize<FailedValidationResponseModel>())
                .Execute(() => response = dispatcherMessage.EndPointResponse.JsonDeserialize<FailedResponseModel>());

            List<ErrorItem> errorItems = null;

            switch (response)
            {

                case FailedValidationResponseModel failedValidationResponse:
                    {
                        var validationMessage = await requestManager.GetResultMessageByRsCode((int)RsCodeType.WrongInputParameters);
                        errorItems = failedValidationResponse.ErrorMessage?.Where(e => !e.Key.Trim().Contains(' '))?.Select(e =>
                      new ErrorItem
                      {
                          Desc = validationMessage.FaMessage,
                          Code = validationMessage.RsCode,
                          ParamName = e.Key.Split('.').LastOrDefault(),
                          ParamPath = e.Key
                      }).ToList();
                        break;
                    }
                case FailedResponseModel _:
                default:
                    {
                        errorItems = null;
                        break;
                    }
            }
            return (response, errorItems);
        }


        private static void CalculateHeaderReqAsync(DispatcherMessage dispatcherMessage, ILogger logger, string chakadReq)
        {
            var payload = dispatcherMessage.GetExtraValue<string>(InquiryBranchFileConsts.SignHeaderPayload);
            if (string.IsNullOrEmpty(payload))
                throw new MediatorException("Mediator.Ex.Chakad.HeaderCalculator NotFound Step", (int)RsCodeType.UnknownError);

            payload += chakadReq;
             CalculateHeadersAsync(dispatcherMessage, logger, payload);

        }

        private static void CalculateHeadersAsync(DispatcherMessage dispatcherMessage, ILogger logger, string payload)
        {
            var signature = GenerateJwt(dispatcherMessage,logger, payload, true, detachPayload: true);

            var auth = $"{dispatcherMessage.ApiOptions[InquiryBranchFileConsts.Username]}:{dispatcherMessage.ApiOptions[InquiryBranchFileConsts.Password]}";
            var headersDictionary = new Dictionary<string, string>()
            {
                { InquiryBranchFileConsts.JwsSignature, signature },
                { InquiryBranchFileConsts.Authorization, $"Basic {Convert.ToBase64String(auth.ConvertToBytes())}" },
            };
            HeadersHelper.AddHeaders(dispatcherMessage, headersDictionary);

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
