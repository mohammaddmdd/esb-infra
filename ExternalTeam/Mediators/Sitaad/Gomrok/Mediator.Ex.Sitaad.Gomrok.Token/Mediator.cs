using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.Ex.Sitaad.Gomrok.Token.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Mediator.Ex.Sitaad.Gomrok.Token.Helpers;
using Mediator.Ex.Sitaad.Gomrok.Token.Models;
using Mediator.Ex.Sitaad.Gomrok.Token.Shared;
using Microsoft.Extensions.Logging;
using System.Net;

namespace Mediator.Ex.Sitaad.Gomrok.Token
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var useCache = false;
            var redisKeyName = MediatorConst.SitaadGomrokToken;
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
                    CalculateHeaders(dispatcherMessage);
                }
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                if (useCache)
                    await cacheService.ReleaseLock(MediatorConst.SitaadGomrokToken);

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
                    throw new MediatorException("SitaadGomrokTokenHasError", (int)RsCodeType.ErrorInServiceProviderResponse);

                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("SitaadGomrokTokenResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ?? throw new MediatorException("SitaadGomrokTokenResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                if (string.IsNullOrWhiteSpace(response.AccessToken))
                    throw new MediatorException("SitaadGomrokTokenAccessTokenIsEmpty", (int)RsCodeType.ErrorInServiceProviderResponse);

                var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                var result = Result.Set(message, response);

                dispatcherMessage.EndPointResponse = result.ToSafeJson();

                TimeSpan? expireTimespan = null;
                var expireTime = !string.IsNullOrWhiteSpace(response.ExpiresIn) ? response.ExpiresIn.ToSafeInt() : dispatcherMessage.ApiOptions[MediatorConst.TokenExpireTime].ToSafeInt();
                if (expireTime > 0)
                    expireTimespan = TimeSpan.FromMilliseconds(expireTime);

                if (useCache && !string.IsNullOrWhiteSpace(response.AccessToken))
                    await cacheService.SetAsync(MediatorConst.SitaadGomrokToken, result.ResultData.ToSafeJson(), expireTimespan);

                dispatcherMessage.SetExtraValue(MediatorConst.SitaadGomrokToken, $"Bearer {response.AccessToken}");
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
                    await cacheService.ReleaseLock(MediatorConst.SitaadGomrokToken);
            }
        }

        #region Private Methods

        private static void SetResultFromCache(DispatcherMessage dispatcherMessage, Message message, RedisData redisData)
        {
            var result = Result.Set(message, redisData);
            dispatcherMessage.EndPointResponse = result.ToSafeJson();
            dispatcherMessage.SetExtraValue(MediatorConst.SitaadGomrokToken, $"Bearer {result?.ResultData?.AccessToken}");
            dispatcherMessage.IsPreMediationStep = true;
        }

        private static void SendRequest(DispatcherMessage dispatcherMessage)
        {
            var outputRequest = OutputRequest.Set(dispatcherMessage.ApiOptions[MediatorConst.GrantTypeValue],
                                                  dispatcherMessage.ApiOptions[MediatorConst.UsernameValue],
                                                  dispatcherMessage.ApiOptions[MediatorConst.PasswordValue]);

            dispatcherMessage.UrlEncodeParams = outputRequest;
            dispatcherMessage.ContentType = MediatorConst.UrlEncodedContentType;
            dispatcherMessage.HttpMethod = HttpMethodType.Post;
        }

        private static void CalculateHeaders(DispatcherMessage dispatcherMessage)
        {
            var clientId = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ClientIdValue);
            var clientSecret = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ClientSecretValue);
            var auth = $"Basic {Convert.ToBase64String($"{clientSecret}:{clientId}".ConvertToBytes())}";

            var headersKeyValues = new Dictionary<string, string>
            {
                { MediatorConst.Authorization, auth},                
                { MediatorConst.ContentTypeKey, MediatorConst.UrlEncodedContentType },
            };

            HeadersHelper.AddHeaders(dispatcherMessage, headersKeyValues);
        }

        #endregion
    }
}
