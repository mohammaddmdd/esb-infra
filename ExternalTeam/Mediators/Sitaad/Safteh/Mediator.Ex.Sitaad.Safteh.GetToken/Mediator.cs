using System.Net;
using Microsoft.Extensions.Logging;
using Mediator.Ex.Sitaad.Safteh.GetToken.Models;
using Mediator.Ex.Sitaad.Safteh.GetToken.Shared;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Mediator.Ex.Sitaad.Safteh.GetToken.Helpers;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Sitaad.Safteh.GetToken.Models.SubModels;

//ESBEX-3782
namespace Mediator.Ex.Sitaad.Safteh.GetToken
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
                        {
                            SendRequest(dispatcherMessage);
                            dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                            CalculateHeaders(dispatcherMessage);
                        }
                        else
                        {
                            var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                            var redisDataDeserialized = redisData.JsonDeserialize<RedisData>();
                            SetResultFromCache(dispatcherMessage, message, redisDataDeserialized);
                            await cacheService.ReleaseLock(redisKeyName);
                        }
                    }
                    else
                    {
                        var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                        var redisDataDeserialized = redisData.JsonDeserialize<RedisData>();
                        SetResultFromCache(dispatcherMessage, message, redisDataDeserialized);
                    }
                }
                else
                {
                    SendRequest(dispatcherMessage);
                    dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                    CalculateHeaders(dispatcherMessage);
                }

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
                if (dispatcherMessage.StatusCode != HttpStatusCode.OK)
                    throw new MediatorException("SitaadSaftehV1HasError", (int)RsCodeType.ErrorInServiceProviderResponse);

                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("SitaadSaftehV1ResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ?? throw new MediatorException("SaftehTokenV3HovitaResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                if (string.IsNullOrWhiteSpace(response.Result?.Data?.Result?.Data?.AccessToken))
                    throw new MediatorException("SitaadSaftehV1AccessTokenIsEmpty", (int)RsCodeType.ErrorInServiceProviderResponse);

                var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                var result = Result.Set(message, response);

                dispatcherMessage.EndPointResponse = result.ToSafeJson();

                TimeSpan? expireTimespan = null;
                var expireTime = !string.IsNullOrWhiteSpace(response.Result?.Data?.Result?.Data?.ExpiresIn) ? response.Result.Data.Result.Data.ExpiresIn.ToSafeDouble() : dispatcherMessage.ApiOptions[MediatorConst.TokenExpireTime].ToSafeDouble();
                if (expireTime > 0)
                    expireTimespan = TimeSpan.FromMilliseconds(expireTime);

                if (useCache && !string.IsNullOrWhiteSpace(response.Result.Data.Result.Data.AccessToken))
                    await cacheService.SetAsync(MediatorConst.SaftehTokenKeyName, result.ResultData.ToSafeJson(), expireTimespan);

                dispatcherMessage.SetExtraValue(MediatorConst.SaftehTokenKeyName, response.Result.Data.Result.Data.AccessToken);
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

        private static void SetResultFromCache(DispatcherMessage dispatcherMessage, Message message, RedisData redisData)
        {
            var result = Result.Set(message, redisData);
            dispatcherMessage.EndPointResponse = result.ToSafeJson();
            dispatcherMessage.SetExtraValue(MediatorConst.SaftehTokenKeyName, result?.ResultData?.AccessToken);
            dispatcherMessage.IsPreMediationStep = true;
        }

        private static void SendRequest(DispatcherMessage dispatcherMessage)
        {
            var clientId = dispatcherMessage.ApiOptions[MediatorConst.ClientId];
            var clientSecret = dispatcherMessage.ApiOptions[MediatorConst.ClientSecret];
            var grantType = dispatcherMessage.ApiOptions[MediatorConst.GrantType];            
            var outputRequest = OutputRequest.Set(clientId, clientSecret, grantType);
            dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
            dispatcherMessage.HttpMethod = HttpMethodType.Post;
        }

        private static void CalculateHeaders(DispatcherMessage dispatcherMessage)
        {
            var pid = dispatcherMessage.ApiOptions[MediatorConst.PidValue];
            var apiKey = dispatcherMessage.ApiOptions[MediatorConst.ApiKeyValue];

            var headersKeyValues = new Dictionary<string, string>
            {
                    { MediatorConst.ContentTypeKey, MediatorConst.JsonContentType },
                    { MediatorConst.PidKey, pid },
                    { MediatorConst.ApiKey, apiKey },
            };

            HeadersHelper.AddHeaders(dispatcherMessage, headersKeyValues);
        }

        #endregion
    }
}