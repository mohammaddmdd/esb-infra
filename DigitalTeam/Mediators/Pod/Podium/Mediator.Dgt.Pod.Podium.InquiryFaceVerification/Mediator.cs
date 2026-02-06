using Mediator.Dgt.Pod.Podium.InquiryFaceVerification.Helpers;
using Mediator.Dgt.Pod.Podium.InquiryFaceVerification.Models;
using Mediator.Dgt.Pod.Podium.InquiryFaceVerification.Models.ResponseModels;
using Mediator.Dgt.Pod.Podium.InquiryFaceVerification.Shared;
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

namespace Mediator.Dgt.Pod.Podium.InquiryFaceVerification
{
    /// <summary>
    /// ESBDGT-254 , ESBDGT-555 ,ESBDGT-867
    /// استعلام تطبیق ویدئو  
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
                    { ConstVariables.Token , dispatcherMessage.ApiOptions[Settings.PodPodiumToken] },
                    { ConstVariables.TokenIssuer, dispatcherMessage.ApiOptions[Settings.TokenIssuer] }
                };
                HeadersHelper.AddOrUpdateRange(requestHeaders, dispatcherMessage);

                dispatcherMessage.UrlEncodeParams = OutputRequest.Create(inputRequest, dispatcherMessage.ApiOptions[Settings.ScProductId],
                                                                                       dispatcherMessage.ApiOptions[Settings.ScApiKey],
                                                                                       dispatcherMessage.ApiOptions[Settings.BusinessId]);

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
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();

                if (response == null)
                    throw new MediatorException("InquiryFaceVerificationResponseIsNull", (int)RsCodeTypes.UnknownError);

                MessageDto messageDto = new MessageDto();

                if (!string.IsNullOrWhiteSpace(response.Result?.Result))
                    messageDto = await SetResultOnValidResponse(requestManager, response, logger);
                else
                    messageDto = await SetResultOnInValidResponse(requestManager, response);

                Message message = messageDto.Message;

                var duplicateCodes = dispatcherMessage.StaticValues[messageDto.Provider.DuplicateSourceName].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                if (duplicateCodes.Contains(messageDto.Provider.ErrorCode.ToSafeString()))
                    message.FaMessage = messageDto.Provider.Message.ToSafeString();

                if (message.RsCode == (int)RsCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(messageDto.Provider.Message))
                    message.FaMessage = messageDto.Provider.Message;

                dispatcherMessage.EndPointResponse = Result.Create(message, response, messageDto.ResponseInnerResult?.Result, messageDto.ResponseAiResult).ToSafeJson();
                dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;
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

        private async Task<MessageDto> SetResultOnInValidResponse(IRequestManager requestManager, Response response)
        {
            Message message = response.HasError.GetValueOrDefault(true)
                ? await requestManager.GetThirdPartyResultMessages(ConstVariables.DgtPodPodiumSource, response.ErrorCode.ToSafeString())
                : await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.UnknownError);
            return MessageDto.Create(message, response.ErrorCode.ToSafeString(), Settings.DuplicateCodes, response.Message);
        }

        private async Task<MessageDto> SetResultOnValidResponse(IRequestManager requestManager, Response response, ILogger logger)
        {
            ResponseInnerResult responseInnerResult = null;
            ResponseAiResult responseAiResult = null;
            MessageDto messageDto;
            Message message;

            if (!response.HasError.GetValueOrDefault(true))
            {
                try
                {
                    responseInnerResult = JsonConvert.DeserializeObject<ResponseInnerResult>(response.Result?.Result);
                }
                catch (Exception ex)
                {
                    logger.LogWarning($"{"InquiryFaceVerificationResponseIsNotDeserializable"}{ex.Message}");
                }

                if (responseInnerResult != null)
                {
                    if (!responseInnerResult.HasError.GetValueOrDefault(true))
                    {
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult);
                        messageDto = MessageDto.Create(message, ((int)RsCodeTypes.SuccessResult).ToSafeString(), Settings.DuplicateCodes, responseInnerResult.StatusText);
                    }
                    else
                    {
                        message = await requestManager.GetThirdPartyResultMessages(ConstVariables.DgtPodiumAiProviderSource, responseInnerResult.StatusCode.ToSafeString());
                        messageDto = MessageDto.Create(message, responseInnerResult.StatusCode.ToSafeString(), Settings.AiDuplicateCodes, responseInnerResult.StatusText);
                    }

                    //if (!string.IsNullOrWhiteSpace(responseInnerResult.Result?.Result))
                    //{
                    //    try
                    //    {
                    //        responseAiResult = JsonConvert.DeserializeObject<ResponseAiResult>(responseInnerResult.Result.Result);
                    //    }
                    //    catch (Exception ex)
                    //    {
                    //        logger.LogWarning($"{"InquiryFaceVerificationResponseAiIsNotDeserializable"}{ex.Message}");
                    //        message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.UnknownError);
                    //        messageDto = MessageDto.Create(message, ((int)RsCodeTypes.UnknownError).ToSafeString(), Settings.AiDuplicateCodes, responseInnerResult.StatusText);
                    //    }
                    //}
                }
                else
                {
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.UnknownError);
                    messageDto = MessageDto.Create(message, ((int)RsCodeTypes.UnknownError).ToSafeString(), Settings.DuplicateCodes, response.Message);
                }
            }
            else
            {
                message = await requestManager.GetThirdPartyResultMessages(ConstVariables.DgtPodPodiumSource, response.ErrorCode.ToSafeString());
                messageDto = MessageDto.Create(message, response.ErrorCode.ToSafeString(), Settings.DuplicateCodes, response.Message);
            }

            messageDto.ResponseInnerResult = responseInnerResult;
            messageDto.ResponseAiResult = responseInnerResult.Result?.Result;//responseAiResult;

            return messageDto;
        }
    }
}
