using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.Ex.Sitaad.Stamp.BuyStamp.Helpers;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Mediator.Ex.Sitaad.Stamp.BuyStamp.Shared;
using Mediator.Ex.Sitaad.Stamp.BuyStamp.Models;
using Microsoft.Extensions.Logging;

//ESBEX-3426
namespace Mediator.Ex.Sitaad.Stamp.BuyStamp
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var pidValue = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.PackageIdValue);
                var apiKeyValue = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ApiKeyValue);
                var accessIdValue = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.AccessIdValue);
                var token = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.TokenValue);

                var trackingCode = (await cacheService.QueuePopAsync<long>(MediatorConst.SitaadBuyStamp)).ToSafeString();
                var outputRequest = OutputRequest.Create(inputRequest, accessIdValue, trackingCode);
                dispatcherMessage.SetExtraValue(MediatorConst.TrackingCodeKey, trackingCode);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
                dispatcherMessage.ContentType = MediatorConst.ContentTypeValue;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                CalculateHeader(dispatcherMessage, pidValue, apiKeyValue, token);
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
                    throw new MediatorException("SitaadResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ?? throw new MediatorException("SitaadResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                Result result;
                Message message;

                var trackingCode = dispatcherMessage.GetExtraValue<string>(MediatorConst.TrackingCodeKey);

                if (response.Result?.Status is null)
                    result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse), trackingCode);
                else
                {
                    var configSuccessCodes = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.SuccessCodes);
                    var successCodes = !string.IsNullOrWhiteSpace(configSuccessCodes) ? configSuccessCodes.SplitString(",") : new string[] { "200", "201" };
                    var data = response.Result.Data;

                    if (successCodes.Contains(response.Result.Status.StatusCode?.ToSafeString()))
                    {
                        if (data is null)
                            result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse), trackingCode);
                        else
                        {
                            if (data.ApiGatewayStatusCode is null)
                                message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse);
                            else if ((int)data.ApiGatewayStatusCode == 0 || (int)data.ApiGatewayStatusCode == 1)
                                message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                            else
                                message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, data.ApiGatewayStatusCode.ToSafeString());

                            if (message.RsCode == (int)RsCodeType.InvalidServerResponse && data.ApiGatewayMessages.AnyNotNull())
                            {
                                message.FaMessage = data.ApiGatewayMessages.FirstOrDefault();
                                result = Result.Create(message, trackingCode, data);
                            }
                            else
                                result = Result.Create(message, trackingCode, data);
                        }
                    }
                    else
                    {
                        message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, response.Result.Status.StatusCode.ToSafeString());
                        result = Result.Create(message, trackingCode);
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

        public static void CalculateHeader(DispatcherMessage dispatcherMessage, string apikey, string pid, string token)
        {
            var headerKeyValue = new Dictionary<string, string>()
            {
                { MediatorConst.TokenKey, token},
                { MediatorConst.ApiKey, apikey },
                { MediatorConst.PackageIdKey, pid},
                { MediatorConst.ContentTypeKey, MediatorConst.ContentTypeValue}
            };

            HeadersHelper.AddHeaders(dispatcherMessage, headerKeyValue);
        }

        #endregion
    }
}
