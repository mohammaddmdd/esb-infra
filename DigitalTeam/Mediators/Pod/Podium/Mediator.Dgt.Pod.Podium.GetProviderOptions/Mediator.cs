using Mediator.Dgt.Pod.Podium.GetProviderOptions.Models;
using Mediator.Dgt.Pod.Podium.GetProviderOptions.Models.ResponseModels;
using Mediator.Dgt.Pod.Podium.GetProviderOptions.Shared;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HeaderHelper = Mediator.Dgt.Pod.Podium.GetProviderOptions.Helpers.HeaderHelper;

namespace Mediator.Dgt.Pod.Podium.GetProviderOptions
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

                var requestHeaders = new Dictionary<string, string>
                {
                    { "_token_", dispatcherMessage.ApiOptions["PodToken"] },
                    { "_token_issuer_", dispatcherMessage.ApiOptions["Dgt-PodPodiumGetProviderOptions-TokenIssuer"] },
                    { "Content-Type", ConstVariables.ContentTypeUrlEncoded }
                };

                HeaderHelper.AddOrUpdateRange(requestHeaders, dispatcherMessage);
                dispatcherMessage.ContentType = ConstVariables.ContentTypeUrlEncoded;
                dispatcherMessage.UrlEncodeParams = OutputRequest.Create(inputRequest,
                    dispatcherMessage.ApiOptions["Dgt-PodPodiumGetProviderOptions-ScProductId"],
                    dispatcherMessage.ApiOptions["Dgt-PodPodiumGetProviderOptions-ScApiKey"]);
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException("GetProviderOptionsIsNull", (int)RsCodeTypes.UnknownError);

                ResponseDto responseDto = new ResponseDto();
                if (string.IsNullOrWhiteSpace(response.Result?.Result))
                    responseDto = await SetResultOnInvalidResponse(requestManager, response);
                else
                    responseDto = await SetResultOnValidResponse(requestManager, response, logger);

                var duplicateCodes = dispatcherMessage.StaticValues["GetProviderOptionsDuplicateCodes"].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                if (duplicateCodes.Contains(response.ErrorCode.ToSafeString()))
                    responseDto.Message.FaMessage = response.Message.ToSafeString();

                if (responseDto.Message.RsCode == (int)RsCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(response?.Message))
                    responseDto.Message.FaMessage = response.Message;

                dispatcherMessage.EndPointResponse = Result.Create(responseDto?.Message, response, responseDto?.ResponseInnerResult, logger).ToSafeJson();
                dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;
                dispatcherMessage.SetExtraValue($"RESPONSE-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse);
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }

        private async Task<ResponseDto> SetResultOnValidResponse(IRequestManager requestManager, Response response, ILogger logger)
        {
            Message message = null;
            ResponseInnerResult responseInnerResult = null;

            try
            {
                responseInnerResult = JsonConvert.DeserializeObject<ResponseInnerResult>(response.Result?.Result);
            }
            catch (Exception ex)
            {
                logger.LogWarning($"GetProviderOptionsIsNotDeserializeable:{ex.Message}");
                message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.UnknownError);
            }

            if (responseInnerResult != null)
            {
                if (!response.HasError.GetValueOrDefault(true))
                {
                    message = (responseInnerResult.Options == null) && (responseInnerResult.AvailableOptions == null) ?
                         await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.InvalidValue) :
                         await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult);
                }
                else
                    message = await requestManager.GetThirdPartyResultMessages("DgtPodPodiumSource", response.ErrorCode);
            }

            return new ResponseDto { Message = message, ResponseInnerResult = responseInnerResult };
        }

        private async Task<ResponseDto> SetResultOnInvalidResponse(IRequestManager requestManager, Response response)
        {
            Message message = null;
            ResponseInnerResult responseInnerResult = null;

            if (response.HasError.GetValueOrDefault(true))
                message = await requestManager.GetThirdPartyResultMessages("DgtPodPodiumSource", response.ErrorCode);
            else
                message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.UnknownError);

            return new ResponseDto { Message = message, ResponseInnerResult = responseInnerResult };
        }
    }
}
