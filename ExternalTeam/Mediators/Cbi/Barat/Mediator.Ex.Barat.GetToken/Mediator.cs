using Mediator.Ex.Barat.GetToken.Helpers;
using Mediator.Ex.Barat.GetToken.Models;
using Mediator.Ex.Barat.GetToken.Models.SubModels;
using Mediator.Ex.Barat.GetToken.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Linq;
using System.Text;

//ESBEX-3461//ESBEX-3699
namespace Mediator.Ex.Barat.GetToken
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var redisKeyName = MediatorConst.BaratToken;
            var useCache = false;

            try
            {
                if (dispatcherMessage.StaticValues.TryGetValue(MediatorConst.RedisKeyName, out var extraKey) && !string.IsNullOrWhiteSpace(extraKey))
                    redisKeyName += extraKey;
                dispatcherMessage.SetExtraValue(MediatorConst.RedisKey, redisKeyName);

                if (dispatcherMessage.ApiOptions.TryGetValue(MediatorConst.UseCache, out var hasUseCache))
                    useCache = hasUseCache.ToSafeBool();

                if (useCache)
                {
                    var token = await cacheService.GetKey<string>(redisKeyName);
                    if (string.IsNullOrWhiteSpace(token))
                    {
                        await cacheService.GetLock(redisKeyName);
                        token = await cacheService.GetKey<string>(redisKeyName);
                        if (string.IsNullOrWhiteSpace(token))
                        {
                            CalculateHeader(dispatcherMessage);
                            SendRequest(dispatcherMessage);
                        }
                        else
                        {
                            SetResultFromCache(dispatcherMessage, await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult), token);
                            await cacheService.ReleaseLock(redisKeyName);
                        }
                    }
                    else
                        SetResultFromCache(dispatcherMessage, await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult), token);
                }
                else
                {
                    CalculateHeader(dispatcherMessage);
                    SendRequest(dispatcherMessage);
                }
            }
            catch (Exception ex)
            {
                if (useCache)
                    await cacheService.ReleaseLock(redisKeyName);

                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            string redisKeyName = string.Empty;
            bool useCache = false;

            try
            {
                redisKeyName = dispatcherMessage.GetExtraValue<string>(MediatorConst.RedisKey);
                if (dispatcherMessage.ApiOptions.TryGetValue(MediatorConst.UseCache, out var hasUseCache))
                    useCache = hasUseCache.ToSafeBool();

                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("EndPointResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ?? throw new MediatorException("BaratTokenResponseIsNull", (int)RsCodeType.InvalidServerResponse);
                Result result;

                if (response is null || string.IsNullOrWhiteSpace(response.Token))
                    result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse));
                else
                {
                    result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult), response);

                    dispatcherMessage.SetExtraValue(MediatorConst.BaratToken, $"{MediatorConst.Bearer} {response.Token}");

                    if (useCache)
                    {
                        TimeSpan? expireTimeSpan = null;
                        var expireTime = response.ExpiresInMinute != null ? response.ExpiresInMinute.Value : CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ExpireTime).ToSafeInt();
                        if (expireTime > 0)
                            expireTimeSpan = TimeSpan.FromMinutes(expireTime);

                        var redisData = RedisData.Set(response);
                        await cacheService.SetAsync(redisKeyName, redisData.ToSafeJson(), expireTimeSpan);
                    }
                }

                dispatcherMessage.EndPointResponse = result.ToSafeJson();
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
                    await cacheService.ReleaseLock(redisKeyName);
            }
        }

        #region PrivateMethod

        private static void CalculateHeader(DispatcherMessage dispatcherMessage)
        {
            var username = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.Username);
            var password = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.Password);
            var auth = $"{username}:{password}";
            var authHeader = $"{MediatorConst.Basic} " + Convert.ToBase64String(Encoding.UTF8.GetBytes(auth));

            var headersKeyValues = new Dictionary<string, string>
            {
                { MediatorConst.ContentType ,MediatorConst.JsonContentType},
                { MediatorConst.Authorization ,authHeader },
            };

            HeadersHelper.AddHeaders(dispatcherMessage, headersKeyValues);
        }

        private static void SendRequest(DispatcherMessage dispatcherMessage)
        {
            dispatcherMessage.ContentType = MediatorConst.JsonContentType;
            dispatcherMessage.HttpMethod = HttpMethodType.Post;
        }

        private static void SetResultFromCache(DispatcherMessage dispatcherMessage, Message message, string response)
        {
            var cacheData = response.JsonDeserialize<RedisData>();

            dispatcherMessage.EndPointResponse = Result.Create(message, cacheData).ToSafeJson();
            dispatcherMessage.SetExtraValue(MediatorConst.BaratToken, $"{MediatorConst.Bearer} {cacheData.Token}");
            dispatcherMessage.ContentType = MediatorConst.JsonContentType;
            dispatcherMessage.IsPreMediationStep = true;
        }

        #endregion
    }
}
