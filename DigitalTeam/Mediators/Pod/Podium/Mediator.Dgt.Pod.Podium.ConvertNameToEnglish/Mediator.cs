using Mediator.Dgt.Pod.Podium.ConvertNameToEnglish.Helpers;
using Mediator.Dgt.Pod.Podium.ConvertNameToEnglish.Models;
using Mediator.Dgt.Pod.Podium.ConvertNameToEnglish.Models.ResponseModels;
using Mediator.Dgt.Pod.Podium.ConvertNameToEnglish.Shared;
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

namespace Mediator.Dgt.Pod.Podium.ConvertNameToEnglish
{
    /// <summary>
    /// ESBDGT-232
    /// تبدیل نام و نام خانوادگی فارسی به انگلیسی
    /// </summary>
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var requestHeaders = new Dictionary<string, string>
                {
                    { "_token_", dispatcherMessage.ApiOptions[Settings.ApiToken] },
                    { "_token_issuer_", dispatcherMessage.ApiOptions[Settings.TokenIssuer] }
                };
                HeadersHelper.AddOrUpdateRange(requestHeaders, dispatcherMessage);
                dispatcherMessage.UrlEncodeParams = OutputRequest.Create(inputRequest,
                    dispatcherMessage.ApiOptions[Settings.ScProductId], dispatcherMessage.ApiOptions[Settings.ScApiKey]);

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
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                Message message = new Message();
                ResponseInnerResult responseInnerResult = null;
                Response response = null;
                MessageDto messageDto = new MessageDto();

                if (dispatcherMessage.IsSuccessStatusCode)
                {
                    response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                    if (response == null)
                        throw new MediatorException("ConvertNameToEnglishResponseIsNull", (int)RsCodeTypes.UnknownError);

                    if (!response.HasError.GetValueOrDefault(true) && response.ErrorCode.ToSafeString() == PodPodiumErrorCode.Success)
                    {
                        try
                        {
                            responseInnerResult = JsonConvert.DeserializeObject<ResponseInnerResult>(response.Result?.Result);
                        }
                        catch (Exception ex)
                        {
                            logger.LogWarning($"ConvertNameToEnglishIsNotDeserializeAble:{ex.Message}");
                            message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.UnknownError);
                            messageDto = MessageDto.Create(message, ((int)RsCodeTypes.UnknownError).ToSafeString(), Settings.DuplicateSourceName, "");
                        }
                        if (responseInnerResult != null)
                        {
                            if (response.ErrorCode.ToSafeString() == PodPodiumErrorCode.Success && responseInnerResult?.ErrorCode.ToSafeString() == PodPodiumErrorCode.PodiumAiProviderSuccess)
                                message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult);
                            else
                                message = await requestManager.GetThirdPartyResultMessages(ConstVariables.DgtPodiumAiProviderSource, responseInnerResult?.ErrorCode.ToSafeString());

                            messageDto = MessageDto.Create(message, responseInnerResult?.ErrorCode.ToSafeString(), Settings.AiDuplicateSourceName, responseInnerResult?.Message);
                        }
                    }
                    else
                    {
                        message = await requestManager.GetThirdPartyResultMessages(ConstVariables.DgtPodPodiumSource, response.ErrorCode.ToSafeString());
                        messageDto = MessageDto.Create(message, response?.ErrorCode.ToSafeString(), Settings.DuplicateSourceName, response?.Message);
                    }
                }
                else
                {
                    message = await requestManager.GetThirdPartyResultMessages(ConstVariables.DgtPodPodiumSource, dispatcherMessage.StatusCode.ToSafeString());
                    messageDto = MessageDto.Create(message, null, Settings.DuplicateSourceName, null);
                }

                var duplicateCodes = dispatcherMessage.StaticValues[messageDto.Provider.DuplicateSourceName].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                if (duplicateCodes.Contains(messageDto.Provider.ErrorCode.ToSafeString()))
                    message.FaMessage = messageDto.Provider.Message.ToSafeString();

                if (message.RsCode == (int)RsCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(messageDto.Provider.Message))
                    message.FaMessage = messageDto.Provider.Message;

                if (message.RsCode != (int)RsCodeTypes.SuccessResult)
                    responseInnerResult = null;

                dispatcherMessage.EndPointResponse = Result.Create(message, response, responseInnerResult).ToSafeJson();
                dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;
            }
            catch (MediatorException ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }
    }
}
