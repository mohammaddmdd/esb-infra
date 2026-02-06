using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Mediator.Ex.FavaCar.Token.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Ex.FavaCar.Token
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var redisKeyName = "FavaCarToken";
            var useCache = false;

            try
            {
                if (dispatcherMessage.StaticValues.TryGetValue("Ex-FavaCar-RedisKeyName", out var extraKey))
                    redisKeyName += extraKey;

                dispatcherMessage.SetExtraValue("RedisKey", redisKeyName);

                useCache = dispatcherMessage.ApiOptions["Ex-FavaCar-UseCache"].ToSafeBool();

                if (useCache)
                {
                    var token = await cacheService.GetKey<string>(redisKeyName);
                    if (string.IsNullOrEmpty(token))
                    {
                        await cacheService.GetLock(redisKeyName);
                        token = await cacheService.GetKey<string>(redisKeyName);

                        if (string.IsNullOrEmpty(token))
                            SendRequest(dispatcherMessage);
                        else
                        {
                            SetResultFromCach(dispatcherMessage, await requestManager.GetResultMessageByRsCode(1), token);
                            await cacheService.ReleaseLock(redisKeyName);
                        }
                    }
                    else
                        SetResultFromCach(dispatcherMessage, await requestManager.GetResultMessageByRsCode(1), token);
                }
                else
                    SendRequest(dispatcherMessage);
            }
            catch (Exception ex)
            {
                if (useCache)
                    await cacheService.ReleaseLock(redisKeyName);
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            string redisKeyName = string.Empty;
            bool useCache = false;

            try
            {
                redisKeyName = dispatcherMessage.GetExtraValue<string>("RedisKey");
                useCache = dispatcherMessage.ApiOptions["Ex-FavaCar-UseCache"].ToSafeBool();

                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("FavaCarTokenResponseEmpty", 4129);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();

                if (!response.Success || string.IsNullOrEmpty(response?.Result?.AccessToken))
                    throw new MediatorException("FavaCarTokenResponseNull", 3563);


                if (useCache)
                {
                    if (response.Result.ExpireInSeconds == null || response.Result.ExpireInSeconds == 0)
                        throw new MediatorException("FavaCarExpireInSecondsNull", 3563);

                    var decreaseCacheTokenTime = dispatcherMessage.ApiOptions["Ex-FavaCar-DecreaseCacheTokenTimeMin"].ToSafeInt();

                    var tokenExpiresIn = TimeSpan.FromSeconds(response.Result.ExpireInSeconds.GetValueOrDefault(0)) - TimeSpan.FromMinutes(decreaseCacheTokenTime);
                    var redisData = RedisData.Set(response);
                    await cacheService.SetAsync(redisKeyName, redisData.ToJson(), tokenExpiresIn);
                }

                dispatcherMessage.EndPointResponse = Result.Set(await requestManager.GetResultMessageByRsCode(1), response).ToJson();
                dispatcherMessage.SetExtraValue("FavaCarToken", $"Bearer {response.Result.AccessToken}");
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
            finally
            {
                if (useCache)
                    await cacheService.ReleaseLock(redisKeyName);
            }
        }

        #region Private Methods

        private void SetResultFromCach(DispatcherMessage dispatcherMessage, Message message, string response)
        {
            var redisData = response.JsonDeserialize<RedisData>();
            dispatcherMessage.EndPointResponse = Result.Set(message, redisData).ToJson();
            dispatcherMessage.SetExtraValue("FavaCarToken", $"Bearer {redisData.AccessToken}");
            dispatcherMessage.IsPreMediationStep = true;
            dispatcherMessage.ContentType = "application/json";
        }

        private void SendRequest(DispatcherMessage dispatcherMessage)
        {
            var outputRequest = OutputRequest.Set(
                dispatcherMessage.ApiOptions["Ex-FavaCar-UserName"],
                dispatcherMessage.ApiOptions["Ex-FavaCar-Password"]
                );

            dispatcherMessage.SecondaryBodyBytes = outputRequest.ToJson().ConvertToBytes();
            dispatcherMessage.HttpMethod = HttpMethodType.Post;
            dispatcherMessage.ContentType = "application/json";
        }

        #endregion
    }
}