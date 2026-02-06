using System;
using System.Net;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Mediator.Ex.SaftehV3Hovita.Token.Models;
using Mediator.Ex.SaftehV3Hovita.Token.Shared;
using Mediator.Ex.SaftehV3Hovita.Token.Helpers;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Mediator.Ex.SaftehV3Hovita.Token.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

//ESBEX-2804
namespace Mediator.Ex.SaftehV3Hovita.Token
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var useCache = false;
            var redisKeyName = MediatorConst.SaftehTokenKeyName;
            try
            {
                useCache = dispatcherMessage.ApiOptions[MediatorConst.UseCache].ToSafeBool();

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
                            dispatcherMessage.ContentType = MediatorConst.UrlEncodedContentType;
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
                    dispatcherMessage.ContentType = MediatorConst.UrlEncodedContentType;
                    CalculateHeaders(dispatcherMessage);
                }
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
                    throw new MediatorException("SaftehV3HovitaHasError", (int)RsCodeType.ErrorInServiceProviderResponse);

                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("SaftehTokenV3HovitaResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);
                
                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ?? throw new MediatorException("SaftehTokenV3HovitaResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                if (string.IsNullOrWhiteSpace(response.AccessToken))
                    throw new MediatorException("SaftehV3HovitaAccessTokenIsEmpty", (int)RsCodeType.ErrorInServiceProviderResponse);

                var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                var result = Result.Set(message, response);

                dispatcherMessage.EndPointResponse = result.ToSafeJson();

                TimeSpan? expireTimespan = null;
                var expireTime = !string.IsNullOrWhiteSpace(response.ExpiresIn) ? response.ExpiresIn.ToSafeInt() : dispatcherMessage.ApiOptions[MediatorConst.TokenExpireTime].ToSafeInt();
                if (expireTime > 0)
                    expireTimespan = TimeSpan.FromMilliseconds(expireTime);

                if (useCache && !string.IsNullOrWhiteSpace(response.AccessToken))                
                    await cacheService.SetAsync(MediatorConst.SaftehTokenKeyName, result.ResultData.ToSafeJson(), expireTimespan);                    
                
                dispatcherMessage.SetExtraValue(MediatorConst.SaftehTokenKeyName, response.AccessToken);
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
            var outputRequest = OutputRequest.Set(dispatcherMessage.ApiOptions[MediatorConst.GrantType], dispatcherMessage.ApiOptions[MediatorConst.ClientId], dispatcherMessage.ApiOptions[MediatorConst.ClientSecret]);
            dispatcherMessage.UrlEncodeParams = outputRequest;
            dispatcherMessage.HttpMethod = HttpMethodType.Post;            
        }

        private static void CalculateHeaders(DispatcherMessage dispatcherMessage)
        {
            var headersKeyValues = new Dictionary<string, string>
            {
                    { MediatorConst.ContentTypeKey, MediatorConst.UrlEncodedContentType }
            };

            HeadersHelper.AddHeaders(dispatcherMessage, headersKeyValues);
        }

        #endregion
    }
}