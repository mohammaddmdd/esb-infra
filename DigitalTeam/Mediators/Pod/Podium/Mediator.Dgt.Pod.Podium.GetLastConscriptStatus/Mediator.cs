using Mediator.Dgt.Pod.Podium.GetLastConscriptStatus.Helpers;
using Mediator.Dgt.Pod.Podium.GetLastConscriptStatus.Models;
using Mediator.Dgt.Pod.Podium.GetLastConscriptStatus.Models.ResponseModels;
using Mediator.Dgt.Pod.Podium.GetLastConscriptStatus.Shared;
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
using System.Net;

namespace Mediator.Dgt.Pod.Podium.GetLastConscriptStatus
{
    /// <summary>
    /// ESBDGT-861
    /// سرویس نظام وظیفه در بستر افرا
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
                    { ConstVariables.Authorization , $"bearer {dispatcherMessage.ApiOptions[Settings.PodPodiumToken]}" }
                };


                HeadersHelper.AddHeaders(dispatcherMessage, requestHeaders);

                dispatcherMessage.SecondaryBodyBytes = OutputRequest.
                    Create(inputRequest, dispatcherMessage.ApiOptions[Settings.ScProductId], dispatcherMessage.ApiOptions[Settings.ScApiKey]).ToSafeJson().ConvertToBytes();

                dispatcherMessage.HttpMethod = HttpMethodType.Post;

                dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;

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
                    throw new MediatorException(ConstVariables.NullResponseMediatorExceptionMsg, (int)RsCodeTypes.UnknownError);


                MessageDto messageDto = new MessageDto();

                if (!string.IsNullOrEmpty(response.Result))
                    messageDto = await SetResultOnValidResponse(requestManager, response, logger);
                else
                    messageDto = await SetResultOnInValidResponse(requestManager, response);

                Message message = messageDto.Message;

                var duplicateCodes = dispatcherMessage.StaticValues[messageDto.Provider.DuplicateSourceName].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                if (duplicateCodes.Contains(messageDto.Provider.Result.ToSafeString()))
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
            ResponseConscriptStatus responseData = null;
            MessageDto messageDto = null;
            Message message;
            
            if (response.HttpStatusCode.ToSafeInt() >= (int)StatusCodeSuccess.Min && response.HttpStatusCode.ToSafeInt() < (int)StatusCodeSuccess.Max)
            {
                try
                {
                    string result = JsonConvert.DeserializeObject<string>(response.Result);
                    responseData = JsonConvert.DeserializeObject<ResponseConscriptStatus>(result);
                }
                catch (Exception ex)
                {
                    logger.LogWarning($"{"GetLastConscriptStatusResponseIsNotDeserializable"}_{ex.Message}");
                }


                message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult);
                messageDto = MessageDto.Create(message, ((int)RsCodeTypes.SuccessResult).ToSafeString(), Settings.ProviderDuplicateCode, response.Message);

            }
            else
            {
                message = await requestManager.GetThirdPartyResultMessages(ConstVariables.DgtPodiumGetLastConscriptStatusSource, response.HttpStatusCode.ToSafeString());
                messageDto = MessageDto.Create(message, responseData?.Result.ToSafeString(), Settings.ProviderDuplicateCode, response.Message);
            }


            messageDto.ResponseInnerResult = responseData;

            return messageDto;
        }



    }
}
