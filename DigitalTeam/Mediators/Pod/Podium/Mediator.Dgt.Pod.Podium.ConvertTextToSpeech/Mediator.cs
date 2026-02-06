using Mediator.Dgt.Pod.Podium.ConvertTextToSpeech.Helpers;
using Mediator.Dgt.Pod.Podium.ConvertTextToSpeech.Models;
using Mediator.Dgt.Pod.Podium.ConvertTextToSpeech.Models.ResponseModels;
using Mediator.Dgt.Pod.Podium.ConvertTextToSpeech.Shared;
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

namespace Mediator.Dgt.Pod.Podium.ConvertTextToSpeech;

/// <summary>
/// ESBDGT-826 تبدیل متن به گفتار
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
                                                                                   logger);
            dispatcherMessage.HttpMethod = HttpMethodType.Post;

            dispatcherMessage.ContentType = ConstVariables.ContentTypeUrlencoded;

        }
        catch (MediatorException)
        {
            throw;
        }
        catch (Exception ex)
        {
            logger.MediatorInFlowCatch($"Unhandled - {ex.Message}", ex);
            throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
        }
    }

    public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
    {
        try
        {
            var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();

            if (response == null)
                throw new MediatorException("Response ConvertTextToSpeech Is Null", (int)RsCodeTypes.UnknownError);

            MessageDto messageDto = new MessageDto();

            if (!response.HasError.GetValueOrDefault(true))
                messageDto = await SetResultOnValidResponse(requestManager, response, logger);
            else
                messageDto = await SetResultOnInValidResponse(requestManager, response);

            Message message = messageDto.Message;

            var duplicateCodes = dispatcherMessage.StaticValues[Settings.DuplicateCode].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
            if (duplicateCodes.Contains(response.ErrorCode.ToSafeString()))
                message.FaMessage = response.Message.ToSafeString();

            if (message.RsCode == (int)RsCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(response?.Message))
                message.FaMessage = response.Message;

            dispatcherMessage.EndPointResponse = Result.Create(message, response, messageDto.ResponseInnerResult).ToSafeJson();
            
            dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;
        }
        catch (MediatorException)
        {
            throw;
        }
        catch (Exception ex)
        {
            logger.MediatorOutFlowCatch($"Unhandled - {ex.Message}", ex);
            throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
        }
    }

    private async Task<MessageDto> SetResultOnInValidResponse(IRequestManager requestManager, Response response)
    {
        Message message = response.HasError.GetValueOrDefault(true)
            ? await requestManager.GetThirdPartyResultMessages(ConstVariables.DgtPodPodiumSource, response.ErrorCode.ToSafeString())
            : await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.UnknownError);
        return MessageDto.Create(message, response.ErrorCode.ToSafeString(), Settings.DuplicateCode, response.Message);
    }

    private async Task<MessageDto> SetResultOnValidResponse(IRequestManager requestManager, Response response, ILogger logger)
    {
        ResponseInnerResult responseResultConvertTextToSpeech = null;
        MessageDto messageDto = null;
        Message message;
        try
        {
            responseResultConvertTextToSpeech = JsonConvert.DeserializeObject<ResponseInnerResult>(response.Result?.Result);
        }
        catch (Exception ex)
        {
            logger.LogError($"{"ConvertTextToSpeechResultInResultIsNotDeserializable "}{ex}"); 
            logger.LogError($"{"ConvertTextToSpeechResultInResultIsNotDeserializable "}{ex.Message}");
            logger.LogError($"{"response.Result.Result is "}{response.Result?.Result}"); 
        }

        if (responseResultConvertTextToSpeech != null)
        {
            if (responseResultConvertTextToSpeech.Error.GetValueOrDefault(true) || responseResultConvertTextToSpeech.Invoice.Error.GetValueOrDefault(true))
            {
                message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.UnknownError);
                messageDto = MessageDto.Create(message, ((int)RsCodeTypes.UnknownError).ToSafeString(), Settings.DuplicateCode, message.FaMessage);
            }
            else
            {
                message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult);
                messageDto = MessageDto.Create(message, ((int)RsCodeTypes.SuccessResult).ToSafeString(), Settings.DuplicateCode, response.Message);
                
                messageDto.ResponseInnerResult = responseResultConvertTextToSpeech;
            }

        }
        else
        {
            message = await requestManager.GetThirdPartyResultMessages(ConstVariables.DgtPodPodiumSource, response.ErrorCode.ToSafeString());
            messageDto = MessageDto.Create(message, response.ErrorCode.ToSafeString(), Settings.DuplicateCode, response.Message);
        }


        return messageDto;
    }


}
