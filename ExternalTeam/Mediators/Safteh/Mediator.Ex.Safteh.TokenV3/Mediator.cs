using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Mediator.Ex.Safteh.TokenV3.Models;
using Mediator.Ex.Safteh.TokenV3.Shared;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

//ESBEX-2728
namespace Mediator.Ex.Safteh.TokenV3
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var redisKeyName = MediatorConst.SaftehTokenKeyName;
            var useCache = false;
            try
            {

                useCache = dispatcherMessage.ApiOptions[MediatorConst.UseCache].ToSafeBool();
                if (dispatcherMessage.ApiOptions.TryGetValue(MediatorConst.RedisKeyExtraName, out var extraKeyName) && !string.IsNullOrWhiteSpace(extraKeyName))
                    redisKeyName += extraKeyName;

                if (useCache)
                {
                    var redisData = await cacheService.GetKey<string>(redisKeyName);
                    if (string.IsNullOrWhiteSpace(redisData))
                    {
                        await cacheService.GetLock(redisKeyName);
                        redisData = await cacheService.GetKey<string>(redisKeyName);

                        if (string.IsNullOrWhiteSpace(redisData))
                            SendRequest(dispatcherMessage);
                        else
                        {
                            var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                            SetResultFromCache(dispatcherMessage, message, redisData);
                            await cacheService.ReleaseLock(redisKeyName);
                        }
                    }
                    else
                    {
                        var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                        SetResultFromCache(dispatcherMessage, message, redisData);
                    }
                }
                else
                    SendRequest(dispatcherMessage);

                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
            }
            catch (Exception ex)
            {
                if (useCache)
                    await cacheService.ReleaseLock(MediatorConst.SaftehTokenKeyName);
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var useCache = dispatcherMessage.ApiOptions[MediatorConst.UseCache].ToSafeBool();
            try
            {
                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("SaftehTokenV3ResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();
                if (response is null)
                    throw new MediatorException("SaftehTokenV3ResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                if (string.IsNullOrWhiteSpace(response.Token))
                    throw new MediatorException("SaftehTokenV3IsFailed", (int)RsCodeType.ErrorInServiceProviderResponse);

                TimeSpan? expireTimespan = null;
                var expireTime = dispatcherMessage.ApiOptions[MediatorConst.TokenExpireTime].ToSafeInt();

                if (expireTime > 0)
                    expireTimespan = TimeSpan.FromHours(expireTime);

                if (useCache)
                    await cacheService.SetAsync(MediatorConst.SaftehTokenKeyName, response.Token, expireTimespan);

                var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                var result = Result.Set(message, response);

                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.SetExtraValue(MediatorConst.SaftehTokenKeyName, response.Token);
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
            finally
            {
                if (useCache)
                    await cacheService.ReleaseLock(MediatorConst.SaftehTokenKeyName);
            }
        }

        #region Private Methods

        private static void SetResultFromCache(DispatcherMessage dispatcherMessage, Message message, string token)
        {
            var result = Result.SetRedis(message, token);
            dispatcherMessage.EndPointResponse = result.ToSafeJson();
            dispatcherMessage.SetExtraValue(MediatorConst.SaftehTokenKeyName, token);
            dispatcherMessage.IsPreMediationStep = true;
        }

        private static void SendRequest(DispatcherMessage dispatcherMessage)
        {
            var outputRequest = OutputRequest.Set(dispatcherMessage.ApiOptions[MediatorConst.UserName], dispatcherMessage.ApiOptions[MediatorConst.Password]);
            dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
            dispatcherMessage.HttpMethod = HttpMethodType.Post;
        }
        #endregion
    }
}