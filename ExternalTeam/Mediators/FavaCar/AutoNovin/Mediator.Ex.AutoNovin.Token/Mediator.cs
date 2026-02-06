using Microsoft.Extensions.Logging;
using Mediator.Ex.AutoNovin.Token.Models;
using Mediator.Ex.AutoNovin.Token.Shared;
using Mediator.Ex.AutoNovin.Token.Helpers;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Ex.AutoNovin.Token.Models.SubModels;

//ESBEX-3897
namespace Mediator.Ex.AutoNovin.Token
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var redisKeyName = MediatorConst.RedisKey;
            var useCache = false;

            try
            {
                if (dispatcherMessage.StaticValues.TryGetValue("Ex-AutoNovin-RedisKeyName", out var extraKey))
                    redisKeyName += extraKey;

                dispatcherMessage.SetExtraValue("RedisKey", redisKeyName);

                useCache = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.UseCacheKey).ToSafeBool();

                if (useCache)
                {
                    var token = await cacheService.GetKey<string>(redisKeyName);
                    if (string.IsNullOrEmpty(token))
                    {
                        await cacheService.GetLock(redisKeyName);
                        token = await cacheService.GetKey<string>(redisKeyName);

                        if (string.IsNullOrEmpty(token))
                        {
                            SendRequest(dispatcherMessage);
                        }
                        else
                        {
                            SetResultFromCache(dispatcherMessage, await requestManager.GetResultMessageByRsCode((int)RsCodeType.Success), token);
                            await cacheService.ReleaseLock(redisKeyName);
                        }
                    }
                    else
                    {
                        SetResultFromCache(dispatcherMessage, await requestManager.GetResultMessageByRsCode((int)RsCodeType.Success), token);
                    }
                }
                else
                {
                    SendRequest(dispatcherMessage);
                }
            }
            catch (Exception ex)
            {
                if (useCache)
                    await cacheService.ReleaseLock(redisKeyName);
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.GeneralError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            string redisKeyName = string.Empty;
            bool useCache = false;

            try
            {
                redisKeyName = dispatcherMessage.GetExtraValue<string>("RedisKey");
                useCache = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.UseCacheKey).ToSafeBool();

                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("AutoNovinTokenResponseEmpty", (int)RsCodeType.GeneralError);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();

                if (response == null || !response.Success.GetValueOrDefault() || response.Result == null || string.IsNullOrEmpty(response.Result.AccessToken))
                    throw new MediatorException("AutoNovinTokenResponseNull", (int)RsCodeType.GeneralError);

                if (useCache)
                {
                    if (response.Result.ExpireInSeconds == null || response.Result.ExpireInSeconds == 0)
                        throw new MediatorException("AutoNovinExpireInSecondsNull", (int)RsCodeType.GeneralError);

                    var decreaseCacheTokenTime = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.DecreaseCacheTokenTimeMinKey).ToSafeInt();
                    var tokenExpiresIn = TimeSpan.FromSeconds(response.Result.ExpireInSeconds.GetValueOrDefault(0)) - TimeSpan.FromMinutes(decreaseCacheTokenTime);
                    var redisData = RedisData.Set(response);
                    await cacheService.SetAsync(redisKeyName, redisData.ToSafeJson(), tokenExpiresIn);
                }

                dispatcherMessage.EndPointResponse = Result.Set(await requestManager.GetResultMessageByRsCode(1), response).ToSafeJson();

                dispatcherMessage.SetExtraValue("AutoNovinToken", $"Bearer {response.Result.AccessToken}");
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);                
                throw new MediatorException(ex.Message, (int)RsCodeType.GeneralError);
            }
            finally
            {
                if (useCache)
                    await cacheService.ReleaseLock(redisKeyName);
            }
        }

        #region Private Methods

        private void SetResultFromCache(DispatcherMessage dispatcherMessage, Message message, string response)
        {
            var redisData = response.JsonDeserialize<RedisData>();
            dispatcherMessage.EndPointResponse = Result.Set(message, redisData).ToSafeJson();
            dispatcherMessage.SetExtraValue("AutoNovinToken", $"Bearer {redisData.AccessToken}");
            dispatcherMessage.IsPreMediationStep = true;
            dispatcherMessage.ContentType = "application/json";
        }

        private void SendRequest(DispatcherMessage dispatcherMessage)
        {
            var outputRequest = OutputRequestModels.Set(
                CommonHelper.GetConfig(dispatcherMessage, MediatorConst.UserNameKey),
                CommonHelper.GetConfig(dispatcherMessage, MediatorConst.PasswordKey)
            );

            dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
            dispatcherMessage.HttpMethod = HttpMethodType.Post;
            dispatcherMessage.ContentType = "application/json";
        }
        
        #endregion
    }
}
