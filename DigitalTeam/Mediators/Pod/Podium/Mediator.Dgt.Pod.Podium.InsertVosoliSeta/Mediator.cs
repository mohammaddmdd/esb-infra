using Mediator.Dgt.Pod.Podium.InsertVosoliSeta.Helpers;
using Mediator.Dgt.Pod.Podium.InsertVosoliSeta.Models;
using Mediator.Dgt.Pod.Podium.InsertVosoliSeta.Models.OutputRequstModels;
using Mediator.Dgt.Pod.Podium.InsertVosoliSeta.Models.ResponseModels;
using Mediator.Dgt.Pod.Podium.InsertVosoliSeta.Shared;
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

namespace Mediator.Dgt.Pod.Podium.InsertVosoliSeta
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var header = new Dictionary<string, string>
                {
                    { ConstVariables.Token, dispatcherMessage.ApiOptions[Settings.PodiumToken] },
                    { ConstVariables.TokenIssuer, dispatcherMessage.ApiOptions[Settings.TokenIssuer] },
                    { ConstVariables.ScWrapper, dispatcherMessage.ApiOptions[Settings.ScWrapper] },
                };

                HeadersHelper.AddHeaders(header, dispatcherMessage);
                dispatcherMessage.UrlEncodeParams = OutputRequest.Create(OutputRequestBody.Create(inputRequest, logger).ToJson(),
                    dispatcherMessage.ApiOptions[Settings.ScProductId],
                    dispatcherMessage.ApiOptions[Settings.ScApiKey]);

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
                    throw new MediatorException("InsertVosoliSetaResponseIsNull", (int)RsCodeTypes.UnknownError);

                MessageDto result = new MessageDto();

                if (string.IsNullOrWhiteSpace(response.Result?.Result))
                    result = await SetResultOnInValidResponse(requestManager, response);
                else
                    result = await SetResultOnValidResponse(requestManager, response, logger);

                Message message = result.Message;

                var duplicateCodes = dispatcherMessage.StaticValues[result.Provider.DuplicateSourceName].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                if (duplicateCodes.Contains(result.Provider.ErrorCode.ToSafeString()))
                    message.FaMessage = result.Provider.Message.ToSafeString();

                if (message.RsCode == (int)RsCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(result.Provider.Message))
                    message.FaMessage = result.Provider.Message;

                dispatcherMessage.EndPointResponse = Result.Create(result.Message, response, result.BillInfo).ToSafeJson();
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
            Message message = null;
            MessageDto messageDto;

            try
            {
                responseInnerResult = JsonConvert.DeserializeObject<ResponseInnerResult>(response.Result.Result);
            }
            catch (Exception ex)
            {
                logger.LogWarning($"InsertVosoliSetaResponseIsNotDeserializeAble {ex.Message}");
            }

            if (responseInnerResult != null)
            {
                if (!response.HasError.GetValueOrDefault(true))
                {
                    if (responseInnerResult.ResultCode == (int)RsCodeTypes.PSPSuccessResult && (responseInnerResult.ResultMessage?.Equals("success", StringComparison.CurrentCultureIgnoreCase)).GetValueOrDefault(false))
                    {
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult);
                        messageDto = MessageDto.Create(message, responseInnerResult.ResultCode.ToSafeString(), Settings.PSPDuplicateCodes, responseInnerResult.ResultMessage.ToSafeString());
                    }
                    else
                    {
                        message = await requestManager.GetThirdPartyResultMessages(ConstVariables.PodiumPSPProviderSource, responseInnerResult.ResultCode.ToSafeString());
                        messageDto = MessageDto.Create(message, responseInnerResult.ResultCode.ToSafeString(), Settings.PSPDuplicateCodes, responseInnerResult.ResultMessage);
                    }
                }
                else
                {
                    message = await requestManager.GetThirdPartyResultMessages(ConstVariables.DgtPodPodiumSource, response.ErrorCode.ToSafeString());
                    messageDto = MessageDto.Create(message, response.ErrorCode.ToSafeString(), Settings.DuplicateCodes, response.Message.ToSafeString());
                }
            }
            else
            {
                message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.UnknownError);
                messageDto = MessageDto.Create(message, ((int)RsCodeTypes.UnknownError).ToSafeString(), Settings.DuplicateCodes, response.Message.ToSafeString());
            }

            messageDto.BillInfo = responseInnerResult?.Data;
            return messageDto;
        }
    }
}
