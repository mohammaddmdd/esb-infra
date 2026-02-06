using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.In.Insurance.InsuranceType.Models;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.In.Insurance.InsuranceType
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var insuranceTypeResponse = await requestManager.GetCachedRequest("InsuranceTypeResponse");
                if (string.IsNullOrEmpty(insuranceTypeResponse?.Response))
                {
                    await cacheService.GetLock("InsuranceTypeLock");
                    insuranceTypeResponse = await requestManager.GetCachedRequest("InsuranceTypeResponse");

                    if (!string.IsNullOrEmpty(insuranceTypeResponse?.Response))
                        await cacheService.ReleaseLock("InsuranceTypeLock");
                    else
                    {
                        var cookie = dispatcherMessage.GetExtraValue<string>("Cookie");
                        SendRequestToInsurance(dispatcherMessage, cookie);
                        return;
                    }
                }
                await ReturnCashData(dispatcherMessage, cacheService, insuranceTypeResponse.Response);
            }
            catch (MediatorException)
            {
                await cacheService.ReleaseLock("InsuranceTypeLock");
                throw;
            }
            catch (Exception exception)
            {
                await cacheService.ReleaseLock("InsuranceTypeLock");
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
                    var serializeResult = dispatcherMessage.EndPointResponse.JsonDeserialize<List<ResponseModel>>();
                    await ExtendSessionCacheTime(dispatcherMessage, cacheService);
                    if (serializeResult != null && serializeResult.All(x => x.Success))
                    {
                        var message = await requestManager.GetResultMessageByRsCode(1);
                        serializeResult = serializeResult.Where(x => x.Code.ToLower() == "bimehbadaneh" || x.Code.ToLower() == "bimehshakhssales").ToList();
                        dispatcherMessage.EndPointResponse = ResultModel.Set(message, serializeResult);
                        dispatcherMessage.SetExtraValue("InsuranceType", dispatcherMessage.EndPointResponse);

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
                throw new MediatorException(ex.Message, 0);
            }
            finally
            {
                await cacheService.ReleaseLock("InsuranceTypeLock");
                dispatcherMessage.ContentType = "application/json";
            }
        }
        #region Private Methods
        private static async Task ReturnCashData(DispatcherMessage dispatcherMessage, IBackendCacheService cacheService, string insuranceTypeResponse)
        {
            dispatcherMessage.EndPointResponse = insuranceTypeResponse;
            dispatcherMessage.SetExtraValue("InsuranceType", insuranceTypeResponse);
            dispatcherMessage.IsPreMediationStep = true;
        }
        private void SendRequestToInsurance(IDispatcherMessage dispatcherMessage, string cookie)
        {
            AddSessionToHeader(dispatcherMessage, cookie);
            dispatcherMessage.HttpMethod = HttpMethodType.Get;
            dispatcherMessage.ContentType = "application/json";
        }
        private static async Task ExtendSessionCacheTime(DispatcherMessage dispatcherMessage, IBackendCacheService cacheService)
        {
            var sessionId = dispatcherMessage.GetExtraValue<string>("Cookie");
            var expiry = dispatcherMessage.ApiOptions["InsuranceSessionIdExpireDate"];
            await cacheService.SetAsync("InsuranceSessionIdKey", sessionId,
           TimeSpan.FromMinutes(double.Parse(expiry)));
        }
        private void AddSessionToHeader(IDispatcherMessage dispatcherMessage, string Cookie)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey("Cookie"))
                dispatcherMessage.RequestHeaders.Add("Cookie", new[] { Cookie });
            else
                dispatcherMessage.RequestHeaders["Cookie"] = new[] { Cookie };
        }
        private async void SetDataInCache(DispatcherMessage dispatcherMessage, IRequestManager requestManager)
        {
            var expiry = dispatcherMessage.ApiOptions["InsuranceTypeResponseExpireTime"];
            await requestManager.SetRequestCache(new EsbCacheItemModel
            {
                CacheKey = "InsuranceTypeResponse",
                ExpireTime = TimeSpan.FromDays(double.Parse(expiry)),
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
        private async Task ClearDependentCacheAndMoveBackward(IBackendCacheService cacheService, DispatcherMessage dispatcherMessage)
        {
            await cacheService.DeleteKey("InsuranceSessionIdKey");
            dispatcherMessage.CallBackMediator = dispatcherMessage.GetMediatorName();
            dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.In.Insurance.InsuranceServicesLogin");
        }
        #endregion
    }
}
