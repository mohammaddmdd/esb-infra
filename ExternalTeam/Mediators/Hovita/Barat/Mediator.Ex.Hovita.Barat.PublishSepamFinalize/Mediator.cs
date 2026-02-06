using Mediator.Ex.Hovita.Barat.PublishSepamFinalize.Helpers;
using Mediator.Ex.Hovita.Barat.PublishSepamFinalize.Models;
using Mediator.Ex.Hovita.Barat.PublishSepamFinalize.Shared;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Microsoft.Extensions.Logging;

//ESBEX-3623
namespace Mediator.Ex.Hovita.Barat.PublishSepamFinalize
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var token = dispatcherMessage.GetExtraValue<string>(MediatorConst.TokenValue);
                if (string.IsNullOrWhiteSpace(token))
                    throw new MediatorException("HovitaBaratTokenIsEmpty", (int)RsCodeType.UnknownError);

                var body = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Request}-{MediatorConst.BaratMediatorName}");
                logger.LogInformation($"Data For Deserialize is from : {MediatorConst.BaratMediatorName} And data is : {body}");

                var inputRequest = !string.IsNullOrWhiteSpace(body) ? dispatcherMessage.Body.JsonDeserialize<InputRequest>() : dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                logger.LogInformation($"InPutRequest is : {inputRequest.ToSafeJson()}");
                var terminalId = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.TerminalIdValue);

                var outputRequest = OutputRequest.Create(inputRequest);

                logger.LogInformation($"OutPutRequest is : {outputRequest.ToSafeJson()}");
                CalculateHeader(dispatcherMessage,token, terminalId, inputRequest.ClientInfo);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("EndPointResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ?? throw new MediatorException("ResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                Result result;
                Message message;

                if (response.ResCode != null)
                {
                    if (response.ResCode == 1)
                        result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult), response.Info);
                    else
                    {
                        message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, response.ResCode.ToSafeString());

                        if (message.RsCode == (int)RsCodeType.InvalidServerResponse && !string.IsNullOrWhiteSpace(response.ResMessage))
                            message.FaMessage = response.ResMessage;

                        result = result = Result.Create(message, response.Info);
                    }
                }
                else
                    result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse));

                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        #region Private Methods

        public static void CalculateHeader(DispatcherMessage dispatcherMessage, string token, string terminalId, string clientInfo)
        {
            var headerKeyValue = new Dictionary<string, string>()
            {
                { MediatorConst.Token, token},
                { MediatorConst.TerminalId, terminalId},
                { MediatorConst.ClientInfo, clientInfo},
            };

            HeadersHelper.AddHeaders(dispatcherMessage, headerKeyValue);
        }

        #endregion
    }
}
