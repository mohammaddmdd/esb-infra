using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Mediator.Ex.Sitaad.Shahkar.Token.Shares;
using Mediator.Ex.Sitaad.Shahkar.Token.Models;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.Ex.Sitaad.Shahkar.Token.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Ex.Sitaad.Shahkar.Token
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var redisKeyName = MediatorConst.SitaadShahkarToken;
            var useCache = false;

            try
            {
                if (dispatcherMessage.StaticValues.TryGetValue(MediatorConst.RedisKeyName, out var extraKey))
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
                            SetResultFromCach(dispatcherMessage, await requestManager.GetResultMessageByRsCode(1), token);
                            await cacheService.ReleaseLock(redisKeyName);
                        }
                    }
                    else
                        SetResultFromCach(dispatcherMessage, await requestManager.GetResultMessageByRsCode(1), token);
                }
                else
                {
                    CalculateHeader(dispatcherMessage);
                    SendRequest(dispatcherMessage);
                }
            }
            catch (MediatorException)
            {
                throw;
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
                redisKeyName = dispatcherMessage.GetExtraValue<string>(MediatorConst.RedisKey);

                if (dispatcherMessage.ApiOptions.TryGetValue(MediatorConst.UseCache, out var hasUseCache))
                    useCache = hasUseCache.ToSafeBool();

                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("SitaadShahkarTokenResponseIsEmpty", 4129);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();
                if (string.IsNullOrWhiteSpace(response?.AccessToken))
                    throw new MediatorException("SitaadShahkarTokenResponseIsNull", 4129);

                if (useCache)
                {
                    if (response.ExpiresIn is null || response.ExpiresIn == 0)
                        throw new MediatorException("SitaadShahkarExpireInSecondsIsNull", 4129);

                    var tokenExpiresIn = TimeSpan.FromSeconds(response.ExpiresIn.GetValueOrDefault(0));
                    var redisData = RedisData.Set(response);
                    await cacheService.SetAsync(redisKeyName, redisData.ToSafeJson(), tokenExpiresIn);
                }

                var result = Result.Set(await requestManager.GetResultMessageByRsCode(1), response);

                dispatcherMessage.SetExtraValue(MediatorConst.SitaadShahkarToken, $"{MediatorConst.Bearer} {response.AccessToken}");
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
                throw new MediatorException(ex.Message, 0);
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
            var auth = $"{dispatcherMessage.ApiOptions[MediatorConst.ClientId]}:{dispatcherMessage.ApiOptions[MediatorConst.ClientSecret]}";
            string authBasic = $"{MediatorConst.Basic} {Convert.ToBase64String(auth.ConvertToBytes())}";
            var headersKeyValues = new Dictionary<string, string>
            {
                { MediatorConst.Authorization, authBasic},
                { MediatorConst.ContentType ,MediatorConst.UrlEncoded}
            };
            HeaderHelper.AddHeaders(dispatcherMessage, headersKeyValues);
        }

        private static void SendRequest(DispatcherMessage dispatcherMessage)
        {
            var outputRequest = OutputRequest.Create(
                dispatcherMessage.ApiOptions[MediatorConst.Username],
                dispatcherMessage.ApiOptions[MediatorConst.Password],
                dispatcherMessage.ApiOptions[MediatorConst.GrantType]);

            dispatcherMessage.UrlEncodeParams = outputRequest;
            dispatcherMessage.HttpMethod = HttpMethodType.Post;
            dispatcherMessage.ContentType = MediatorConst.UrlEncoded;
        }

        private static void SetResultFromCach(DispatcherMessage dispatcherMessage, Message message, string response)
        {
            var cacheData = response.JsonDeserialize<RedisData>();
            dispatcherMessage.EndPointResponse = Result.Set(message, cacheData).ToSafeJson();
            dispatcherMessage.SetExtraValue(MediatorConst.SitaadShahkarToken, $"{MediatorConst.Bearer} {cacheData.AccessToken}");
            dispatcherMessage.IsPreMediationStep = true;
            dispatcherMessage.ContentType = MediatorConst.JsonContentType;
        }

        #endregion
    }
}