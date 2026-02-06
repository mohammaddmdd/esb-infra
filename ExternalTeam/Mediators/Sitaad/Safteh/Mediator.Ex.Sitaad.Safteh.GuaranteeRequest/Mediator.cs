using Mediator.Ex.Sitaad.Safteh.GuaranteeRequest.Helpers;
using Mediator.Ex.Sitaad.Safteh.GuaranteeRequest.Models;
using Mediator.Ex.Sitaad.Safteh.GuaranteeRequest.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Ex.Sitaad.Safteh.GuaranteeRequest
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var token = dispatcherMessage.GetExtraValue<string>(MediatorConst.TokenValue);
                if (string.IsNullOrWhiteSpace(token))
                    throw new MediatorException("SitaadSaftehTokenIsEmpty", (int)RsCodeType.UnknownError);

                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var terminalId = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.TerminalIdValue);
                var apiKey = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ApiKeyValue);
                var pid = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.PidValue);
                var clientInfo = inputRequest.ClientInfo;

                CalculateHeader(dispatcherMessage, pid, apiKey, token, terminalId, clientInfo);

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
                    throw new MediatorException("SitaadSaftehResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ?? throw new MediatorException("SitaadSaftehResponseIsNull", (int)RsCodeType.InvalidServerResponse);


                var innerStatus = response.Result?.Data?.Result?.Status;
                var configSuccessCodes = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.SuccessCodes);
                var successCodes = !string.IsNullOrWhiteSpace(configSuccessCodes)
                    ? configSuccessCodes.Split(',').Select(x => x.Trim()).ToArray()
                    : new[] { "200", "201" };

                Result result = null;
                Message message = null;
                var data = response.Result.Data?.Result?.InnerData;
                var info = data?.Info;

                if (innerStatus == null)
                {
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse);
                    result = Result.Create(message, null);
                }
                else
                {
                    var statusCodeStr = innerStatus.StatusCode.ToString();
                    if (successCodes.Contains(statusCodeStr))
                    {
                        if (data == null || string.IsNullOrWhiteSpace(data.ResponseCode))
                        {
                            logger.MediatorOutFlowData("ResponseDataIsNull");
                            message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse);
                            result = Result.Create(message);
                        }
                        else if (data.ResponseCode == "1")
                        {
                            // Success
                            message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                            result = Result.Create(message, info);
                        }
                        else
                        {
                            message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, data.ResponseCode.ToSafeString());

                            if (message.RsCode == (int)RsCodeType.InvalidServerResponse && !string.IsNullOrWhiteSpace(data.ResponseMessage))
                                message.FaMessage = data.ResponseMessage;

                            result = Result.Create(message, info);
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
                dispatcherMessage.SetExtraValue($"{MediatorConst.Response}-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse);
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
            var headerKeyValue = new Dictionary<string, string>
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