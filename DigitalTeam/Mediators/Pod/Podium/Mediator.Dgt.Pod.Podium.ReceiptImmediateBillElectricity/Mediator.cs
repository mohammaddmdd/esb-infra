using Mediator.Dgt.Pod.Podium.ReceiptImmediateBillElectricity.Helpers;
using Mediator.Dgt.Pod.Podium.ReceiptImmediateBillElectricity.Models;
using Mediator.Dgt.Pod.Podium.ReceiptImmediateBillElectricity.Models.ResponseModels;
using Mediator.Dgt.Pod.Podium.ReceiptImmediateBillElectricity.Models.ResultModels;
using Mediator.Dgt.Pod.Podium.ReceiptImmediateBillElectricity.Shared;
using Microsoft.AspNetCore.Http;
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

namespace Mediator.Dgt.Pod.Podium.ReceiptImmediateBillElectricity;

/// <summary>
/// وب سرویس وصول آنی قبوض شرکت توزیع نیروی برق استان ایلام
/// ESBDGT-721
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
                                                                                   dispatcherMessage.ApiOptions[Settings.BankId],
                                                                                   logger);
            dispatcherMessage.HttpMethod = HttpMethodType.Post;

            dispatcherMessage.ContentType = ConstVariables.ContentType;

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
                throw new MediatorException("ReceiptBillElectricityResponseIsNull", (int)RsCodeTypes.UnknownError);

            MessageDto messageDto = new MessageDto();

            if (!string.IsNullOrEmpty(response.Result?.Result))
                messageDto = await SetResultOnValidResponse(requestManager, response, logger);
            else
                messageDto = await SetResultOnInValidResponse(requestManager, response);

            Message message = messageDto.Message;

            var duplicateCodes = dispatcherMessage.StaticValues[messageDto.Provider.DuplicateSourceName].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
            if (duplicateCodes.Contains(messageDto.Provider.ErrorCode.ToSafeString()))
                message.FaMessage = messageDto.Provider.Message.ToSafeString();

            if (message.RsCode == (int)RsCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(messageDto.Provider.Message))
                message.FaMessage = messageDto.Provider.Message;


            dispatcherMessage.EndPointResponse = Result.Create(message, response, messageDto.ResponseInnerResult).ToSafeJson();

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
        return MessageDto.Create(message, response.ErrorCode.ToSafeString(), Settings.DuplicateCode, response.Message);
    }

    private async Task<MessageDto> SetResultOnValidResponse(IRequestManager requestManager, Response response, ILogger logger)
    {
        ResponseReceiptBill responseResultReceiptBill = null;
        MessageDto messageDto = null;
        Message message;
        try
        {
            responseResultReceiptBill = JsonConvert.DeserializeObject<ResponseReceiptBill>(response.Result?.Result);
        }
        catch (Exception ex)
        {
            logger.LogWarning($"{"ReceiptBillElectricityResponseIsNotDeserializable"}{ex.Message}");
        }

        if (responseResultReceiptBill != null)
        {
            if (!response.HasError.GetValueOrDefault(true))
            {
                message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult);
                messageDto = MessageDto.Create(message, ((int)RsCodeTypes.SuccessResult).ToSafeString(), Settings.DuplicateCode, response.Message);
            }
            else
            {
                message = await requestManager.GetThirdPartyResultMessages(ConstVariables.DgtPodiumReceiptImmediateBillElectricitySource, response.Result.StatusCode.ToSafeString());
                messageDto = MessageDto.Create(message, response.Result.StatusCode.ToSafeString(), Settings.ProviderDuplicateCode, response.Message);
            }

        }
        else
        {
            message = await requestManager.GetThirdPartyResultMessages(ConstVariables.DgtPodPodiumSource, response.ErrorCode.ToSafeString());
            messageDto = MessageDto.Create(message, response.ErrorCode.ToSafeString(), Settings.DuplicateCode, response.Message);
        }

        messageDto.ResponseInnerResult = new ResponseInnerResult { Result = responseResultReceiptBill, StatusCode = response.Result.StatusCode };

        return messageDto;
    }


}
