using Mediator.Dgt.Pod.Podium.FaceVerification.Helpers;
using Mediator.Dgt.Pod.Podium.FaceVerification.Models;
using Mediator.Dgt.Pod.Podium.FaceVerification.Models.ResponseModels;
using Mediator.Dgt.Pod.Podium.FaceVerification.Shared;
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

namespace Mediator.Dgt.Pod.Podium.FaceVerification
{
    /// <summary>
    /// ESBDGT-144
    /// سرویس اعلام نتیجه اعتبار سنجی احراز هویت مشتری 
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

                dispatcherMessage.UrlEncodeParams = OutputRequest.Create(inputRequest, dispatcherMessage.ApiOptions[Settings.ScProductId],
                                                                                        dispatcherMessage.ApiOptions[Settings.ScApiKey],
                                                                                        dispatcherMessage.ApiOptions[Settings.CallbackUrl],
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
                    throw new MediatorException("FaceVerificationResponseIsNull", (int)RsCodeTypes.UnknownError);

                MessageDto faceVerificationDto = new MessageDto();

                if (!string.IsNullOrWhiteSpace(response.Result?.Result))
                    faceVerificationDto = await SetResultOnValidResponse(requestManager, response, logger);
                else
                    faceVerificationDto = await SetResultOnInValidResponse(requestManager, response);

                Message message = faceVerificationDto.Message;

                var duplicateCodes = dispatcherMessage.StaticValues[faceVerificationDto.Provider.DuplicateSourceName].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                if (duplicateCodes.Contains(faceVerificationDto.Provider.ErrorCode.ToSafeString()))
                    message.FaMessage = faceVerificationDto.Provider.Message.ToSafeString();

                if (message.RsCode == (int)RsCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(faceVerificationDto.Provider.Message))
                    message.FaMessage = faceVerificationDto.Provider.Message;

                dispatcherMessage.EndPointResponse = Result.Create(message, response).ToSafeJson();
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

            return MessageDto.Create(message, response?.ErrorCode.ToSafeString(), Settings.DuplicateCodes, response?.Message);
        }

        private async Task<MessageDto> SetResultOnValidResponse(IRequestManager requestManager, Response response, ILogger logger)
        {
            ResponseInnerResult responseInnerResult = null;
            MessageDto messageDto = new MessageDto();
            try
            {
                responseInnerResult = JsonConvert.DeserializeObject<ResponseInnerResult>(response.Result?.Result);
            }
            catch (Exception ex)
            {
                logger.LogWarning($"{"FaceVerificationResponseIsNotDeserializable"}{ex.Message}");
                var message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.UnknownError);
                messageDto = MessageDto.Create(message, ((int)RsCodeTypes.UnknownError).ToSafeString(), Settings.DuplicateCodes, "");
            }
            if (responseInnerResult != null)
            {
                var message = !responseInnerResult.HasError.GetValueOrDefault(true)
                    ? await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult)
                    : await requestManager.GetThirdPartyResultMessages(ConstVariables.DgtPodiumAiProviderSource, responseInnerResult.StatusCode.ToSafeString());

                messageDto = MessageDto.Create(message, responseInnerResult.StatusCode.ToSafeString(), Settings.AiDuplicateCodes, responseInnerResult?.Message);
            }
            return messageDto;
        }
    }
}
