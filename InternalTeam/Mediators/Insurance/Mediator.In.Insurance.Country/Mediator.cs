using Mediator.In.Insurance.Country.Models;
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

namespace Mediator.In.Insurance.Country
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var cacheResponse = await requestManager.GetCachedRequest("Country");
                if (string.IsNullOrEmpty(cacheResponse?.Response))
                {
                    await cacheService.GetLock("CountryLock");
                    cacheResponse = await requestManager.GetCachedRequest("Country");
                    if (!string.IsNullOrEmpty(cacheResponse?.Response))
                    {
                        await SetResponseFromCache(dispatcherMessage, requestManager, cacheService, cacheResponse.Response);
                        await cacheService.ReleaseLock("CountryLock");
                        return;
                    }
                }
                else
                {
                    await SetResponseFromCache(dispatcherMessage, requestManager, cacheService, cacheResponse.Response);
                    return;
                }
                var cookie = dispatcherMessage.GetExtraValue<string>("Cookie");
                CallInsurance(dispatcherMessage, cookie);
            }
            catch (MediatorException)
            {
                await cacheService.ReleaseLock("CountryLock");
                throw;
            }
            catch (Exception exception)
            {
                await cacheService.ReleaseLock("CountryLock");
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
                    var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<List<ResponseModel>>();
                    await ExtendSessionCacheTime(dispatcherMessage, cacheService);
                    if (responseModel != null && responseModel.Any() && responseModel.All(item => item.Success))
                    {
                        var message = await requestManager.GetResultMessageByRsCode(1);
                        dispatcherMessage.EndPointResponse = ResultModel.Set(message, responseModel);
                        dispatcherMessage.SetExtraValue("Country", dispatcherMessage.EndPointResponse);
                        await SetDataInCache(dispatcherMessage, requestManager);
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
                await cacheService.ReleaseLock("CountryLock");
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
        private void CallInsurance(DispatcherMessage dispatcherMessage, string cookie)
        {
            AddSessionToHeader(dispatcherMessage, cookie);
            dispatcherMessage.HttpMethod = HttpMethodType.Get;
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
            var insuranceSessionIdExpireDate = dispatcherMessage.ApiOptions["InsuranceSessionIdExpireDate"];
            var expiry = TimeSpan.FromMinutes(double.Parse(insuranceSessionIdExpireDate));
            await cacheService.SetAsync("InsuranceSessionIdKey", sessionId, expiry);
        }
        private static async Task SetResponseFromCache(DispatcherMessage dispatcherMessage, IRequestManager requestManager, IBackendCacheService cacheService, string cacheResponse)
        {
            dispatcherMessage.IsPreMediationStep = true;
            dispatcherMessage.EndPointResponse = cacheResponse;
            dispatcherMessage.SetExtraValue("Country", cacheResponse);
        }
        private static async Task SetDataInCache(DispatcherMessage dispatcherMessage, IRequestManager requestManager)
        {
            var cacheExpiryInDays = double.Parse(dispatcherMessage.ApiOptions["CountryExpireDay"]);
            var expiry = TimeSpan.FromDays(cacheExpiryInDays);
            await requestManager.SetRequestCache(new EsbCacheItemModel
            {
                CacheKey = "Country",
                ExpireTime = expiry,
                EsbCacheItem = new EsbCacheItem
                {
                    Response = dispatcherMessage.EndPointResponse,
                    CacheDateTime = DateTime.Now,
                    Content_Type = "application/json",
                    StatusCode = HttpStatusCode.OK
                }
            },
dispatcherMessage);
        }
        #endregion
    }
}
