using Mediator.Dgt.Pod.Podium.GetProviders.Helpers;
using Mediator.Dgt.Pod.Podium.GetProviders.Models;
using Mediator.Dgt.Pod.Podium.GetProviders.Models.InputRequestModels;
using Mediator.Dgt.Pod.Podium.GetProviders.Models.OutputRequestModels;
using Mediator.Dgt.Pod.Podium.GetProviders.Models.ResponseModels;
using Mediator.Dgt.Pod.Podium.GetProviders.Models.ResultModels;
using Mediator.Dgt.Pod.Podium.GetProviders.Shared;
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
using HeaderHelper = Mediator.Dgt.Pod.Podium.GetProviders.Helpers.HeaderHelper;

namespace Mediator.Dgt.Pod.Podium.GetProviders
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestFromSteps = dispatcherMessage.GetExtraValue<string>($"{ConstVariables.PrefixRequest}-{dispatcherMessage.GetMediatorName()}");

                var inputRequest = string.IsNullOrWhiteSpace(inputRequestFromSteps) ?
                    dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>() :
                    inputRequestFromSteps.JsonDeserialize<InputRequest>();


                var requestHeaders = new Dictionary<string, string>
                {
                    { "_token_",dispatcherMessage.ApiOptions["PodToken"]},
                    { "_token_issuer_",dispatcherMessage.ApiOptions["Dgt-PodPodiumGetProviders-TokenIssuer"]},
                    { "Content-Type", ConstVariables.ContentTypeUrlEncoded }
                };

                HeaderHelper.AddOrUpdateRange(requestHeaders, dispatcherMessage);

                dispatcherMessage.UrlEncodeParams = CommonHelper.Set(OutputRequest.Create(inputRequest).ToJson(),
                                        dispatcherMessage.ApiOptions["Dgt-PodPodiumGetProviders-ScProductId"],
                                        dispatcherMessage.ApiOptions["Dgt-PodPodiumGetProviders-ScApiKey"]);

                dispatcherMessage.ContentType = ConstVariables.ContentTypeUrlEncoded;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodesTypes.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException("GetProvidersIsNull", (int)RsCodesTypes.UnknownError);

                ResponseDto responseDto = new ResponseDto();
                if (string.IsNullOrWhiteSpace(response.Result?.Result))
                    responseDto = await SetResultOnInvalidResponse(requestManager, response);
                else
                    responseDto = await SetResultOnValidResponse(requestManager, response, logger);
                var duplicateCodes = dispatcherMessage.StaticValues["GetProvidersDuplicateCodes"].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                if (duplicateCodes.Contains(response.ErrorCode.ToSafeString()))
                    responseDto.Message.FaMessage = response.Message.ToSafeString();

                if (responseDto.Message.RsCode == (int)RsCodesTypes.UnknownError && !string.IsNullOrWhiteSpace(response?.Message))
                    responseDto.Message.FaMessage = response.Message;

                dispatcherMessage.EndPointResponse = Result.Create(responseDto?.Message, response, responseDto?.ResponseInnerResultQuotes).ToSafeJson();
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
                throw new MediatorException(ex.Message, (int)RsCodesTypes.UnknownError);
            }
        }

        private async Task<ResponseDto> SetResultOnValidResponse(IRequestManager requestManager, Response response, ILogger logger)
        {
            Message message = null;
            ResponseInnerResultQuotes responseInnerResultQuotes = null;

            try
            {
                responseInnerResultQuotes = JsonConvert.DeserializeObject<ResponseInnerResultQuotes>(response.Result?.Result);
            }
            catch (Exception ex)
            {
                logger.LogWarning($"GetProvidersIsNotDeserializeable:{ex.Message}");
                message = await requestManager.GetResultMessageByRsCode((int)RsCodesTypes.UnknownError);
            }

            if (responseInnerResultQuotes != null)
            {
                if (!response.HasError.GetValueOrDefault(true))
                {
                    message = (responseInnerResultQuotes.Quotes == null) ?
                         await requestManager.GetResultMessageByRsCode((int)RsCodesTypes.InvalidValue) :
                         await requestManager.GetResultMessageByRsCode((int)RsCodesTypes.SuccessResult);
                }
                else
                    message = await requestManager.GetThirdPartyResultMessages("PodPodiumGetProvidersSource", response.ErrorCode);
            }

            return new ResponseDto { Message = message, ResponseInnerResultQuotes = responseInnerResultQuotes };
        }

        private async Task<ResponseDto> SetResultOnInvalidResponse(IRequestManager requestManager, Response response)
        {
            Message message = null;
            ResponseInnerResultQuotes responseInnerResultQuotes = null;

            if (response.HasError.GetValueOrDefault(true))
                message = await requestManager.GetThirdPartyResultMessages("DgtPodPodiumSource", response.ErrorCode);
            else
                message = await requestManager.GetResultMessageByRsCode((int)RsCodesTypes.UnknownError);

            return new ResponseDto { Message = message, ResponseInnerResultQuotes = responseInnerResultQuotes };
        }

    }
}
