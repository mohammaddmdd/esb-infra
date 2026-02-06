using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Mediator.Pol.CbiGetToken.Models;
using Mediator.Pol.CbiGetToken.Shared;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using HeaderHelper = Mediator.Pol.CbiGetToken.Helpers.HeaderHelper;
using Mediator.Pol.CbiGetToken.Helpers;

namespace Mediator.Pol.CbiGetToken
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            dispatcherMessage.TotalApiProgressTimeOut = new TimeSpan(0, 2, 0);
            var useCachePolToken = bool.Parse(CommonHelper.GetStaticValueOrApiOption(dispatcherMessage, CbiGetTokenConsts.UseCachePolToken));
            try
            {
                if (useCachePolToken)
                {
                    var key = CbiGetTokenConsts.PolToken;
                    var tokenObj = await cacheService.GetKey<string>(key);
                    if (string.IsNullOrEmpty(tokenObj))
                    {
                        await cacheService.GetLock(CbiGetTokenConsts.PolLock);
                        tokenObj = await cacheService.GetKey<string>(key);
                        if (string.IsNullOrEmpty(tokenObj))
                            GenerateInflow(dispatcherMessage);
                        else
                            CalculateExteraData(dispatcherMessage, tokenObj);
                    }
                    else
                        CalculateExteraData(dispatcherMessage, tokenObj);
                }
                else
                    GenerateInflow(dispatcherMessage);
                dispatcherMessage.SetExtraValue("beforeCall", DateTime.Now);
            }
            catch (Exception ex)
            {
                if (useCachePolToken)
                    await cacheService.ReleaseLock(CbiGetTokenConsts.PolLock);

                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var useCachePolToken = bool.Parse(CommonHelper.GetStaticValueOrApiOption(dispatcherMessage, CbiGetTokenConsts.UseCachePolToken));
            try
            {
                if (!dispatcherMessage.IsSuccessStatusCode)
                {
                    await SetFailedResponse(dispatcherMessage, requestManager, cacheService);
                    return;
                }

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();

                if (string.IsNullOrEmpty(response.StatusCode))
                {
                    var esbResponseTimes = dispatcherMessage.RequestResponse.EsbResponseTimes.SplitString(",").Where(x => !string.IsNullOrWhiteSpace(x)).Select(s => s.Trim()).ToArray();
                    var proxyResponseTimes = dispatcherMessage.RequestResponse.ProxyResponseTimes.SplitString(",").Where(x => !string.IsNullOrWhiteSpace(x)).Select(s => s.Trim()).ToArray();

                    var esbCallTime = TimeSpan.FromMilliseconds(esbResponseTimes[dispatcherMessage.MediatorIndex].ToSafeLong());
                    var proxyCallTime = TimeSpan.FromMilliseconds(proxyResponseTimes[dispatcherMessage.MediatorIndex].ToSafeLong());
                    var dateTimeNow = DateTime.Now;
                    var diffEsbProxyTime = esbCallTime - proxyCallTime;
                    var clearDateTimeNow = dateTimeNow.Add(-diffEsbProxyTime);
                    var srtGregorian = dispatcherMessage.ResponseHeaders.GetValue(CbiGetTokenConsts.GregorianTimeHeader)?.FirstOrDefault();
                    var gregorianDate = DateTime.Parse(srtGregorian);

                    var timeDifference = gregorianDate.Subtract(clearDateTimeNow);
                    var dateTimeFormat = "yyyy/MM/dd HH:mm:ss.fffffff";
                    logger.MediatorOutFlowData($"LocalTime:{dateTimeNow.ToString(dateTimeFormat)} -- EsbCallTime:{esbCallTime} -- ProxyCallTime:{proxyCallTime} -- DiffEsbProxyTime:{diffEsbProxyTime} -- ClearLocalTime:{clearDateTimeNow.ToString(dateTimeFormat)} -- PolTime:{gregorianDate.ToString(dateTimeFormat)} --  TimeDiff:{timeDifference}");

                    //var expireTime = TimeSpan.FromSeconds(response.ExpiresIn) - TimeSpan.FromMinutes(1);
                    var cbiTokenExpireSecond = CommonHelper.GetStaticValueOrApiOption(dispatcherMessage, CbiGetTokenConsts.CbiTokenExpireSecond);
                    var expireTime = TimeSpan.FromSeconds(response.ExpiresIn) - TimeSpan.FromSeconds(cbiTokenExpireSecond.ToSafeLong());
                    var redisData = RedisData.Set(response.AccessToken, timeDifference);

                    dispatcherMessage.SetExtraValue(CbiGetTokenConsts.PolToken, response.AccessToken);
                    dispatcherMessage.SetExtraValue(CbiGetTokenConsts.PolDiffTime, timeDifference);

                    await cacheService.SetAsync(CbiGetTokenConsts.PolToken, redisData.ToJson(), expireTime);
                    await cacheService.ReleaseLock(CbiGetTokenConsts.PolLock);
                    dispatcherMessage.EndPointResponse = response.AccessToken;
                }
                else
                    await SetFailedResponse(dispatcherMessage, requestManager, cacheService);
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
            finally
            {
                if (useCachePolToken)
                    await cacheService.ReleaseLock(CbiGetTokenConsts.PolLock);
            }
        }

        #region PrivateMethods

        private async Task SetFailedResponse(DispatcherMessage dispatcherMessage, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var message = await requestManager.GetResultMessageByRsCode(0);
            dispatcherMessage.EndPointResponse = new
            {
                IsSuccess = false,
                Message = message.FaMessage,
                message.RsCode
            }.ToJson();
            dispatcherMessage.FlowState = false;
            await cacheService.ReleaseLock(CbiGetTokenConsts.PolLock);
        }

        private void CalculateExteraData(DispatcherMessage dispatcherMessage, string tokenObj)
        {
            var response = tokenObj.JsonDeserialize<RedisData>();
            dispatcherMessage.SetExtraValue(CbiGetTokenConsts.PolToken, response.AccessToken);
            dispatcherMessage.SetExtraValue("PolDiffTime", response.TimeDiff);
            dispatcherMessage.IsPreMediationStep = true;
        }

        private static void GenerateInflow(DispatcherMessage dispatcherMessage)
        {
            var outputRequest = OutputRequest.Create(
                CommonHelper.GetStaticValueOrApiOption(dispatcherMessage, CbiGetTokenConsts.Username),
                CommonHelper.GetStaticValueOrApiOption(dispatcherMessage, CbiGetTokenConsts.Password)
                            );

            dispatcherMessage.HttpMethod = HttpMethodType.Post;
            dispatcherMessage.ContentType = CbiGetTokenConsts.JsonContentType;
            dispatcherMessage.SecondaryBodyBytes = outputRequest.ToJson().ConvertToBytes();

            HeaderHelper.Add(dispatcherMessage, CbiGetTokenConsts.Accept, CbiGetTokenConsts.JsonContentType);
        }
        #endregion

    }
}
