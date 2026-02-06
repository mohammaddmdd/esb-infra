using Mediator.Ex.Sitaad.SabteAhval.GetEstelamRI.Helpers;
using Mediator.Ex.Sitaad.SabteAhval.GetEstelamRI.Models;
using Mediator.Ex.Sitaad.SabteAhval.GetEstelamRI.Shared;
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
//ESBEX-3975
namespace Mediator.Ex.Sitaad.SabteAhval.GetEstelamRI
{

    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var apiKey = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ApiKeyValue);
                var pid = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.PackageIdValue);
                var apiUsername = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ApiUserName);
                var apiPassword = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ApiPassword);
                var keyhanUserId = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.KeyhanUserId);
                var KeyhanSerialKey = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.KeyhanSerialKey);
                var contentType = MediatorConst.JsonContentType;

                CalculateHeader(dispatcherMessage, pid, apiKey, contentType);
                var outputRequest = OutputRequest.Create(apiUsername,apiPassword,keyhanUserId,KeyhanSerialKey,inputRequest);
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
                Message message;
                if (response.Result?.Status != null)
                {
                    var configSuccessCodes = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.SuccessCodes);
                    var successCodes = !string.IsNullOrWhiteSpace(configSuccessCodes) ? configSuccessCodes.SplitString(",") : new string[] { "200", "201" };

                    if (successCodes.Contains(response.Result.Status.StatusCode.ToSafeString()))
                    {
                        var data = response.Result.Data;
                        if (data is null)
                            dispatcherMessage.EndPointResponse = FailedResultModel.Set(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse)).ToSafeJson();
                        else
                        {
                            var estelamResponse = data.GetEstelamRiResponse?.Return;

                            if (estelamResponse == null)
                            {
                                message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse);
                                dispatcherMessage.EndPointResponse = FailedResultModel.Set(message).ToSafeJson();
                            }
                            else
                            {
                                if (string.IsNullOrWhiteSpace(estelamResponse.Message))
                                {
                                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                                    dispatcherMessage.EndPointResponse = SuccessResultModel.Set(message, response).ToSafeJson();
                                }
                                else
                                {
                                    message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, estelamResponse.Message);
                                    dispatcherMessage.EndPointResponse = FailedResultModel.Set(message).ToSafeJson();

                                }
                            }
                        }
                    }
                    else
                    {
                        message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, response.Result.Status.StatusCode.ToSafeString());

                        if (message.RsCode == (int)RsCodeType.InvalidServerResponse && !string.IsNullOrWhiteSpace(response.Result.Status.Message))
                            message.FaMessage = response.Result.Status.Message;

                        dispatcherMessage.EndPointResponse = FailedResultModel.Set(message).ToSafeJson();
                    }
                }
                else
                    dispatcherMessage.EndPointResponse = FailedResultModel.Set(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse)).ToSafeJson();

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

        private static void CalculateHeader(DispatcherMessage dispatcherMessage, string pid, string apiKey, string contentType)
        {
            var headerKeyValue = new Dictionary<string, string>()
            {
                { MediatorConst.PackageId, pid },
                { MediatorConst.ApiKey, apiKey },
                { MediatorConst.ContentType, contentType },
            };
            HeadersHelper.AddHeaders(dispatcherMessage, headerKeyValue);
        }

    }
}
