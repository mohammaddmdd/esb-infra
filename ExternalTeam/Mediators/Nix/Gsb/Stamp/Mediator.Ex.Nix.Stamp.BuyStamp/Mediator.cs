using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Mediator.Ex.Nix.Stamp.BuyStamp.Helpers;
using Mediator.Ex.Nix.Stamp.BuyStamp.Models;
using Mediator.Ex.Nix.Stamp.BuyStamp.Shared;
using Microsoft.Extensions.Logging;

//ESBEX-3339
namespace Mediator.Ex.Nix.Stamp.BuyStamp
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                
                var trackingCode = await cacheService.QueuePopAsync<long>(MediatorConst.NixBuyStamp);
                var accessId = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.AccessId);
                var bundleId = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.BundleIdValue);
                var userKey = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.UserKeyValue);
                var token = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.TokenValue);

                dispatcherMessage.SetExtraValue(MediatorConst.TrackingCodeKey, trackingCode);
                var outputRequest = OutputRequest.Create(inputRequest, accessId, trackingCode);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
                dispatcherMessage.ContentType = MediatorConst.ContentTypeValue;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                CalculateHeader(dispatcherMessage, bundleId, userKey, token);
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
                if (string.IsNullOrEmpty(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("NixStampResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ??
                    throw new MediatorException("NixStampResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                Result result;
                Message message;

                var traceId = string.Empty;

                if (dispatcherMessage.ResponseHeaders.TryGetValue(MediatorConst.TraceId, out var headerTraceId))
                    traceId = headerTraceId.FirstOrDefault();

                var trackingCode = dispatcherMessage.GetExtraValue<long>(MediatorConst.TrackingCodeKey);
                if (response.Result?.Status != null)
                {
                    var configSuccessCodes = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.SuccessCodes);
                    var successCodes = !string.IsNullOrWhiteSpace(configSuccessCodes) ? configSuccessCodes.SplitString(",") : new string[] { "200", "201" };

                    if (successCodes.Contains(response.Result.Status.StatusCode.ToSafeString()))
                    {
                        var data = response.Result.Data;
                        if (data is null)
                            result = Result.CreateUnSuccess(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse), trackingCode, traceId: traceId);
                        else if (data.ServiceStatuses != null && data.ServiceStatuses.Count > 0)
                        {
                            if (!string.IsNullOrWhiteSpace(data.ServiceStatuses?.FirstOrDefault()?.Message))
                                message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, data.ServiceStatuses?.FirstOrDefault()?.Message);
                            else
                                message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, data.ServiceStatuses?.FirstOrDefault()?.Status.FirstOrDefault());

                            if (IsSuccessResult(dispatcherMessage, message.RsCode))
                            {
                                message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                                result = Result.CreateSuccess(message, trackingCode, data, traceId);
                            }
                            else
                                result = Result.CreateUnSuccess(message, trackingCode, data, traceId);
                        }
                        else
                        {
                            if (data.ApiGatewayStatusCode is null)
                                message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse);
                            else if ((int)data.ApiGatewayStatusCode == 0)
                                message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                            else
                                message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, data.ApiGatewayStatusCode.ToSafeString());

                            if (IsSuccessResult(dispatcherMessage, message.RsCode))
                            {
                                message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                                result = Result.CreateSuccess(message, trackingCode, data, traceId);
                            }
                            else
                                result = Result.CreateUnSuccess(message, trackingCode, data, traceId);                            
                        }
                    }
                    else
                    {
                        message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, response.Result.Status.StatusCode.ToSafeString());

                        if (message.RsCode == (int)RsCodeType.InvalidServerResponse && !string.IsNullOrWhiteSpace(response.Result.Status.Message))
                            message.FaMessage = response.Result.Status.Message;

                        result = Result.CreateUnSuccess(message, trackingCode, data: null, traceId);
                    }
                }
                else
                    result = Result.CreateUnSuccess(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse), trackingCode, traceId: traceId);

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

        public static void CalculateHeader(DispatcherMessage dispatcherMessage, string bunldeId, string userKey, string token)
        {
            var headerKeyValue = new Dictionary<string, string>()
            {
                { MediatorConst.TokenKey, token},
                { MediatorConst.UserKey, userKey },
                { MediatorConst.BundleIdKey, bunldeId},
                { MediatorConst.ContentTypeKey, MediatorConst.ContentTypeValue}
            };

            HeadersHelper.AddHeaders(dispatcherMessage, headerKeyValue);
        }

        private static bool IsSuccessResult(DispatcherMessage dispatcherMessage, int rscode)
        {
            var successRscodes = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.SuccessRscodes).SplitString(",").Select(int.Parse).ToList();
            return successRscodes.Exists(x => x.Equals(rscode));
        }
        #endregion
    }
}