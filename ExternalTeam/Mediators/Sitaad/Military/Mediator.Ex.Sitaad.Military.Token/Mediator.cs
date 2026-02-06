using Microsoft.Extensions.Logging;
using Mediator.Ex.Sitaad.Military.Token.Shared;
using Mediator.Ex.Sitaad.Military.Token.Models;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Mediator.Ex.Sitaad.Military.Token.Helpers;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Mediator.Ex.Sitaad.Military.Token.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

//ESBEX-3340
namespace Mediator.Ex.Sitaad.Military.Token
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var redisKeyName = MediatorConst.SitaadMilitaryToken;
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
                            SetResultFromCach(dispatcherMessage, await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult), token);
                            await cacheService.ReleaseLock(redisKeyName);
                        }
                    }
                    else
                        SetResultFromCach(dispatcherMessage, await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult), token);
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

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ?? throw new MediatorException("SitaadMilitaryTokenResponseIsNull", (int)RsCodeType.InvalidServerResponse);
                Result result;

                if (response.Result is null)
                    result = Result.Set(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse));
                else
                {
                    var data = response.Result.Data;

                    if (data != null)
                    {
                        if (string.IsNullOrWhiteSpace(data.AccessToken))
                            throw new MediatorException("SitaadMilitaryAccessTokenIsNull", (int)RsCodeType.InvalidServerResponse);

                        result = Result.Set(await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult), data);
                        dispatcherMessage.SetExtraValue(MediatorConst.SitaadMilitaryToken, $"{MediatorConst.Bearer} {data.AccessToken}");                        

                        if (useCache)
                        {
                            TimeSpan? expireTimeSpan = null;
                            var expireTime = data.ExpiresIn != null ? data.ExpiresIn.ToSafeInt() : CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ExpireTime).ToSafeInt();
                            if (expireTime > 0)
                                expireTimeSpan = TimeSpan.FromSeconds(expireTime);
                                                       
                            var redisData = RedisData.Set(data);
                            await cacheService.SetAsync(redisKeyName, redisData.ToSafeJson(), expireTimeSpan);
                        }                 
                    }
                    else
                    {
                        if (response.Result.Status != null)
                        {
                            var message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, response.Result.Status.StatusCode.ToSafeString());
                            if (message.RsCode == (int)RsCodeType.InvalidServerResponse && !string.IsNullOrWhiteSpace(response.Result.Status.Message))
                                message.FaMessage = response.Result.Status.Message;

                            result = Result.Set(message);
                        }
                        else
                            result = Result.Set(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse));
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
            var apiKey = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ApiKeyValue);
            var packageId = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.PackageIdValue);

            var headersKeyValues = new Dictionary<string, string>
            {
                { MediatorConst.ApiKey, apiKey},
                { MediatorConst.PackageId, packageId},
                { MediatorConst.ContentType ,MediatorConst.JsonContentType}
            };

            HeaderHelper.AddHeaders(dispatcherMessage, headersKeyValues);
        }

        private static void SendRequest(DispatcherMessage dispatcherMessage)
        {
            var username = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.Username);
            var password = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.Password);
            var grantType = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.GrantType);
            var clientId = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ClientId);
            var clientSecret = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ClientSecret);

            var outputRequest = OutputRequest.Create(username, password, grantType, clientId, clientSecret);

            dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
            dispatcherMessage.HttpMethod = HttpMethodType.Post;
            dispatcherMessage.ContentType = MediatorConst.JsonContentType;
        }

        private static void SetResultFromCach(DispatcherMessage dispatcherMessage, Message message, string response)
        {
            var cacheData = response.JsonDeserialize<RedisData>();
            dispatcherMessage.EndPointResponse = Result.Set(message, cacheData).ToSafeJson();
            dispatcherMessage.SetExtraValue(MediatorConst.SitaadMilitaryToken, $"{MediatorConst.Bearer} {cacheData.AccessToken}");
            dispatcherMessage.IsPreMediationStep = true;
            dispatcherMessage.ContentType = MediatorConst.JsonContentType;
        }

        #endregion
    }
}