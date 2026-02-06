using Jose;
using Polly;
using System;
using System.Net;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Mediator.Pichak.InquiryTransfer.Shared;
using Mediator.Pichak.InquiryTransfer.Models;
using Mediator.Pichak.InquiryTransfer.Helpers;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;

namespace Mediator.Pichak.InquiryTransfer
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
                var outputRequest = OutputRequest.CreateRequestModel(inputRequest).ToSafeJson();

                CalculateHeaderReqAsync(dispatcherMessage, logger, requestManager, outputRequest);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ConvertToBytes();
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = InqueryTransferConsts.JsonContentType;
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
                var traceId = string.Empty;

                if (dispatcherMessage.ResponseHeaders.TryGetValue(InqueryTransferConsts.RequestTraceId, out var headerTraceId))
                    traceId = headerTraceId.FirstOrDefault();

                if (dispatcherMessage.IsSuccessStatusCode)
                {
                    var message = await requestManager.GetResultMessageByRsCode((int)ResultCodeType.SuccessResult);

                    var successResponseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<SuccessResponse>();
                    dispatcherMessage.EndPointResponse = SuccessResult.CreateResultData(successResponseModel, message, traceId).ToSafeJson();
                    dispatcherMessage.StatusCode = HttpStatusCode.OK;
                }
                else
                    dispatcherMessage.EndPointResponse = await GetEndPointFailedResponse(dispatcherMessage, requestManager, traceId);

                dispatcherMessage.SetExtraValue($"RESPONSE-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse);
                dispatcherMessage.ResponseHeaders = null;
                dispatcherMessage.ContentType = InqueryTransferConsts.JsonContentType;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)ResultCodeType.UnknownError);
            }
        }

        #region Private Methods

        private static void CalculateHeaderReqAsync(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, string pichakReq)
        {
            var payload = dispatcherMessage.GetExtraValue<string>(InqueryTransferConsts.SignHeaderPayload);

            if (string.IsNullOrEmpty(payload))
                throw new MediatorException("Mediator.Pichak.HeaderCalculator NotFound Step", (int)ResultCodeType.UnknownError);

            payload += pichakReq;
            HeadersHelper.CalculateSignHeaderAsync(dispatcherMessage, logger, requestManager, payload);
            HeadersHelper.CalculateAuthHeader(dispatcherMessage);
        }

        private async Task<string> GetEndPointFailedResponse(DispatcherMessage dispatcherMessage, IRequestManager requestManager, string traceId)
        {

            string endPointResponse;
            FailedResponseBase response = null;

            Policy<FailedResponseBase>
                .Handle<Exception>()
                .Fallback((cancellationToken) => response = dispatcherMessage.EndPointResponse.JsonDeserialize<FailedValidationResponse>())
                .Execute(() => response = dispatcherMessage.EndPointResponse.JsonDeserialize<FailedResponse>());

            var message = await requestManager.GetThirdPartyResultMessages(InqueryTransferConsts.SourceName, response.ErrorCode);

            switch (response)
            {
                case FailedResponse _:
                    {
                        endPointResponse = UnSuccessResult.CreateFailedResponse(null, null, message, traceId).ToSafeJson();
                        break;
                    }
                case FailedValidationResponse failedValidationResponse:
                    {
                        var validationMessage = await requestManager.GetResultMessageByRsCode((int)ResultCodeType.WrongInputParameters);
                        endPointResponse = UnSuccessResult.CreateFailedResponse(failedValidationResponse, validationMessage, message, traceId).ToSafeJson();
                        break;
                    }
                default:
                    {
                        message = await requestManager.GetResultMessageByRsCode((int)ResultCodeType.UnknownError);
                        endPointResponse = UnSuccessResult.CreateFailedResponse(null, null, message, traceId).ToSafeJson();
                        break;
                    }
            }
            return endPointResponse;
        }

        #endregion
    }
}
