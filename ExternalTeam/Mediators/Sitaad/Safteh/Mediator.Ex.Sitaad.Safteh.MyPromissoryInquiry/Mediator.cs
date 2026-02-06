using Mediator.Ex.Sitaad.Safteh.MyPromissoryInquiry.Helpers;
using Mediator.Ex.Sitaad.Safteh.MyPromissoryInquiry.Models;
using Mediator.Ex.Sitaad.Safteh.MyPromissoryInquiry.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Ex.Sitaad.Safteh.MyPromissoryInquiry
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var token = dispatcherMessage.GetExtraValue<string>(MediatorConst.TokenValue);
                if (string.IsNullOrWhiteSpace(token))
                    throw new MediatorException("Token is missing", (int)RsCodeType.UnknownError);

                var apiKey = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ApiKeyValue);
                var pid = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.PidValue);
                var terminalId = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.TerminalIdValue);

                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                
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
                    throw new MediatorException("SitaadSaftehResponse is empty", (int)RsCodeType.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ?? throw new MediatorException("SitaadSaftehResponse is null", (int)RsCodeType.InvalidServerResponse);

                Result result = null;
                var innerStatus = response.Result?.Status;

                if (innerStatus == null)
                {
                    result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse));
                }
                else
                {
                    var configSuccessCodes = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.SuccessCodes);
                    var successCodes = !string.IsNullOrWhiteSpace(configSuccessCodes) ? configSuccessCodes.Split(',') : new string[] { "200", "201" };

                    if (successCodes.Contains(innerStatus.StatusCode.ToString()))
                    {
                        var data = response.Result?.Data;

                        if (data == null || string.IsNullOrWhiteSpace(data.ResCode))
                            result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse));
                        else if (data.ResCode == "1")
                            result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult), data.Info);
                        else
                        {
                            var message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, data.ResCode?.ToSafeString());

                            if (message.RsCode == (int)RsCodeType.InvalidServerResponse && !string.IsNullOrWhiteSpace(innerStatus.Message))
                                message.FaMessage = innerStatus.Message;

                            result = Result.Create(message, data.Info);
                        }
                    }
                    else
                    {
                        var message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, innerStatus.StatusCode.ToString());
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

        private static void CalculateHeader(DispatcherMessage dispatcherMessage, string pid, string apiKey, string token, string terminalId, string clientInfo)
        {
            var headerKeyValue = new Dictionary<string, string>()
            {
                { MediatorConst.Token, token },
                { MediatorConst.Pid, pid },
                { MediatorConst.ApiKey, apiKey },
                { MediatorConst.TerminalId, terminalId },
                { MediatorConst.ClientInfo, clientInfo },
                { MediatorConst.ContentType, MediatorConst.ContentTypeValue },
            };
            HeadersHelper.AddHeaders(dispatcherMessage, headerKeyValue);
        }
    }
}
