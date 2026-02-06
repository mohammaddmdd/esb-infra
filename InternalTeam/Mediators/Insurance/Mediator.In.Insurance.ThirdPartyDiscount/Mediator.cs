using Mediator.In.Insurance.ThirdPartyDiscount.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace Mediator.In.Insurance.ThirdPartyDiscount
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var thirdPartyDiscountResponse = await requestManager.GetCachedRequest("ThirdPartyDiscountResponse");
                if (string.IsNullOrEmpty(thirdPartyDiscountResponse?.Response))
                {
                    await cacheService.GetLock("ThirdPartyDiscountLock");
                    thirdPartyDiscountResponse = await requestManager.GetCachedRequest("ThirdPartyDiscountResponse");
                    if (!string.IsNullOrEmpty(thirdPartyDiscountResponse?.Response))
                        await cacheService.ReleaseLock("ThirdPartyDiscountLock");
                    else
                    {
                        var cookie = dispatcherMessage.GetExtraValue<string>("Cookie");
                        SendRequestToInsurance(dispatcherMessage, cookie);
                        return;
                    }
                }
                dispatcherMessage.EndPointResponse = thirdPartyDiscountResponse.Response;
                dispatcherMessage.IsPreMediationStep = true;
                dispatcherMessage.SetExtraValue("ThirdPartyDiscount", dispatcherMessage.EndPointResponse);
            }
            catch (MediatorException)
            {
                await cacheService.ReleaseLock("ThirdPartyDiscountLock");
                throw;
            }
            catch (Exception exception)
            {
                await cacheService.ReleaseLock("ThirdPartyDiscountLock");
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException("InFlowException", 0);
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (dispatcherMessage.StatusCode == HttpStatusCode.OK)
                {
                    var resultModel = dispatcherMessage.EndPointResponse.JsonDeserialize<List<ResponseModel>>();
                    await ExtendSessionCacheTime(dispatcherMessage, cacheService);

                    if (resultModel != null && resultModel.Any() && resultModel.All(x => x.Success))
                    {
                        var message = await requestManager.GetResultMessageByRsCode(1);
                        dispatcherMessage.EndPointResponse = ResultModel.Set(message, resultModel);
                        dispatcherMessage.SetExtraValue("ThirdPartyDiscount", dispatcherMessage.EndPointResponse);
                        SetDataInCache(dispatcherMessage, requestManager);
                    }
                    else
                    {
                        var message = await requestManager.GetResultMessageByRsCode(1651);
                        dispatcherMessage.EndPointResponse = ResultModel.Set(message);
                        dispatcherMessage.StatusCode = HttpStatusCode.BadRequest;
                        dispatcherMessage.FlowState = false;
                    }
                }
                else if (dispatcherMessage.StatusCode == HttpStatusCode.Unauthorized)
                {
                    logger.MediatorOutFlowData("UnAuthorized");
                    await ClearDependentCacheAndMoveBackward(cacheService, dispatcherMessage);
                }
                else
                {
                    var message = await requestManager.GetResultMessageByRsCode(804);
                    dispatcherMessage.EndPointResponse = ResultModel.Set(message);
                    dispatcherMessage.FlowState = false;
                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException("OutFlowException", 0);
            }
            finally
            {
                await cacheService.ReleaseLock("ThirdPartyDiscountLock");
                dispatcherMessage.ContentType = "application/json";
            }
        }
        #region Private Methods
        private void AddSessionToHeader(IDispatcherMessage dispatcherMessage, string cookie)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey("Cookie"))
                dispatcherMessage.RequestHeaders.Add("Cookie", new[] { cookie });
            else
                dispatcherMessage.RequestHeaders["Cookie"] = new[] { cookie };
        }
        private async Task ClearDependentCacheAndMoveBackward(IBackendCacheService cacheService, DispatcherMessage dispatcherMessage)
        {
            await cacheService.DeleteKey("InsuranceSessionIdKey");
            dispatcherMessage.CallBackMediator = dispatcherMessage.GetMediatorName();
            dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.In.Insurance.InsuranceServicesLogin");
        }
        private static async Task ExtendSessionCacheTime(DispatcherMessage dispatcherMessage, IBackendCacheService cacheService)
        {
            var sessionId = dispatcherMessage.GetExtraValue<string>("Cookie");
            var expiry = dispatcherMessage.ApiOptions["InsuranceSessionIdExpireDate"];
            await cacheService.SetAsync("InsuranceSessionIdKey", sessionId, TimeSpan.FromMinutes(double.Parse(expiry)));
        }
        private void SendRequestToInsurance(IDispatcherMessage dispatcherMessage, string cookie)
        {
            AddSessionToHeader(dispatcherMessage, cookie);
            dispatcherMessage.HttpMethod = HttpMethodType.Get;
            dispatcherMessage.ContentType = "application/json";
        }
        private async void SetDataInCache(DispatcherMessage dispatcherMessage, IRequestManager requestManager)
        {
            var expiry = dispatcherMessage.ApiOptions["ThirdPartyDiscountResponseExpireTime"];
            var esbCacheItemModel = new EsbCacheItemModel
            {
                CacheKey = "ThirdPartyDiscountResponse",
                ExpireTime = TimeSpan.FromDays(double.Parse(expiry)),
                EsbCacheItem = new EsbCacheItem
                {
                    Response = dispatcherMessage.EndPointResponse,
                    CacheDateTime = DateTime.Now,
                    Content_Type = "application/json",
                    StatusCode = HttpStatusCode.OK
                }
            };
            await requestManager.SetRequestCache(esbCacheItemModel, dispatcherMessage);
        }
        #endregion
    }
}
