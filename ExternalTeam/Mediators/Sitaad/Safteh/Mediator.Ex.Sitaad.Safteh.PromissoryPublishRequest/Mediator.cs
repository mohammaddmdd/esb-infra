using Mediator.Ex.Sitaad.Safteh.PromissoryPublishRequest.Helpers;
using Mediator.Ex.Sitaad.Safteh.PromissoryPublishRequest.Models;
using Mediator.Ex.Sitaad.Safteh.PromissoryPublishRequest.Shared;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Models;

//ESBEX-3783
namespace Mediator.Ex.Sitaad.Safteh.PromissoryPublishRequest
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var token = dispatcherMessage.GetExtraValue<string>(MediatorConst.TokenValue);
                if (string.IsNullOrWhiteSpace(token))
                    throw new MediatorException("SitaadSaftehTokenV1 Is Empty", (int)RsCodeType.UnknownError);

                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var terminalId = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.TerminalIdValue);
                var apiKey = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ApiKeyValue);
                var pid = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.PidValue);
                                
                CalculateHeader(dispatcherMessage, pid, apiKey, token, terminalId, inputRequest.ClientInfo);
                var outputRequest = OutputRequest.Create(inputRequest);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
                dispatcherMessage.ContentType = MediatorConst.ContentTypeValue;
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

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException("SitaadResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                Result result;
                Message message;
                var innerStatus = response.Result?.Data?.Result?.Status;
               
                if (innerStatus is null)
                    result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse));
                else
                {
                    var configSuccessCodes = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.SuccessCodes);
                    var successStatusCodes = !string.IsNullOrWhiteSpace(configSuccessCodes) ? configSuccessCodes.SplitString(",") : new string[] { "200", "201" };

                    if (successStatusCodes.Contains(innerStatus.StatusCode.ToSafeString()))
                    {
                        var data = response.Result.Data?.Result?.InnerData;
                        if (data?.ResponseCode is null)
                            result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse));
                        else
                        {
                            if (data.ResponseCode == "1")
                                result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult), data.Info);
                            else
                            {
                                message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, data.ResponseCode.ToSafeString());

                                if (message.RsCode == (int)RsCodeType.InvalidServerResponse && !string.IsNullOrWhiteSpace(data.ResponseMessage))
                                    message.FaMessage = data.ResponseMessage;

                                result = Result.Create(message, data.Info);
                            }
                        }
                    }
                    else
                    {
                        message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, innerStatus.StatusCode?.ToSafeString());

                        if (message.RsCode == (int)RsCodeType.InvalidServerResponse && !string.IsNullOrWhiteSpace(innerStatus.Message))
                            message.FaMessage = innerStatus.Message;

                        result = Result.Create(message);
                    }
                }

                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = MediatorConst.ContentTypeValue;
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
        public static void CalculateHeader(DispatcherMessage dispatcherMessage, string pid, string apiKey, string token, string terminalId, string clientInfo)
        {
            var headerKeyValue = new Dictionary<string, string>
            {
                { MediatorConst.Token, token },
                { MediatorConst.Pid, pid },
                { MediatorConst.ApiKey, apiKey },
                { MediatorConst.ContentType, MediatorConst.ContentTypeValue },
                { MediatorConst.TerminalId, terminalId },
                { MediatorConst.ClientInfo, clientInfo },
            };
            HeadersHelper.AddHeaders(dispatcherMessage, headerKeyValue);
        }
        #endregion
    }
}
