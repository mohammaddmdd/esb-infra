using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.VekalatiSaipa.Token.Models;

namespace Mediator.Ex.VekalatiSaipa.Token
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var redisKeyName = "VekalatiSaipaToken";
            var useCache = false;

            try
            {
                if (dispatcherMessage.StaticValues.TryGetValue("Ex-VekalatiSaipa-RedisKeyName", out var extraKey))
                    redisKeyName += extraKey;

                dispatcherMessage.SetExtraValue("RedisKey", redisKeyName);

                useCache = dispatcherMessage.ApiOptions["Ex-VekalatiSaipa-UseCache"].ToSafeBool();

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
                useCache = dispatcherMessage.ApiOptions["Ex-VekalatiSaipa-UseCache"].ToSafeBool();

                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("VekalatiSaipaTokenResponseEmpty", 4129);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();

                if (dispatcherMessage.StatusCode!=System.Net.HttpStatusCode.OK || string.IsNullOrEmpty(response?.Token))
                    throw new MediatorException("VekalatiSaipaTokenResponseNull", 3563);

                if (useCache)
                {                 
                    var tokenTime = dispatcherMessage.ApiOptions["Ex-VekalatiSaipa-TokenTimeSec"].ToSafeInt();
                    var expireTime = TimeSpan.FromSeconds(tokenTime);
                    await cacheService.SetAsync(redisKeyName, response.Token, expireTime);
                }

                dispatcherMessage.EndPointResponse = Result.Set(await requestManager.GetResultMessageByRsCode(1), response).ToJson();
                dispatcherMessage.SetExtraValue("VekalatiSaipaToken", $"Bearer {response.Token}");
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

        private void SetResultFromCach(DispatcherMessage dispatcherMessage, Message message, string token)
        {                        
            dispatcherMessage.SetExtraValue("VekalatiSaipaToken", $"Bearer {token}");
            dispatcherMessage.IsPreMediationStep = true;
            dispatcherMessage.ContentType = "application/json";
        }

        private void SendRequest(DispatcherMessage dispatcherMessage)
        {
            var outputRequest = OutputRequest.Set(
                dispatcherMessage.ApiOptions["Ex-VekalatiSaipa-UserName"],
                dispatcherMessage.ApiOptions["Ex-VekalatiSaipa-Password"]
                );

            dispatcherMessage.SecondaryBodyBytes = outputRequest.ToJson().ConvertToBytes();
            dispatcherMessage.HttpMethod = HttpMethodType.Post;
            dispatcherMessage.ContentType = "application/json";
        }

        #endregion
    }
}
