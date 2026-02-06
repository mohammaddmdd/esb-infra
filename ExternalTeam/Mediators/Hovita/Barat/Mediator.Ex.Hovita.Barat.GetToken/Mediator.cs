using Mediator.Ex.Hovita.Barat.GetToken.Helpers;
using Mediator.Ex.Hovita.Barat.GetToken.Models;
using Mediator.Ex.Hovita.Barat.GetToken.Models.SubModels;
using Mediator.Ex.Hovita.Barat.GetToken.Shared;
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
using StackExchange.Redis;
using System.Net;

//ESBEX-
namespace Mediator.Ex.Hovita.Barat.GetToken
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var useCache = false;
            var redisKeyName = MediatorConst.HovitaTokenKeyName;
            try
            {
                useCache = dispatcherMessage.ApiOptions[MediatorConst.UseCache].ToSafeBool();
                InputRequest inputRequest;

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
                            inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                            CalculateHeaders(dispatcherMessage, inputRequest.ClientInfo);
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
                    inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                    CalculateHeaders(dispatcherMessage, inputRequest.ClientInfo);
                }
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                if (useCache)
                    await cacheService.ReleaseLock(MediatorConst.HovitaTokenKeyName);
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
                    throw new MediatorException("HovitaHasError", (int)RsCodeType.ErrorInServiceProviderResponse);

                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("HovitaResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ?? throw new MediatorException("HovitaResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                if (string.IsNullOrWhiteSpace(response.AccessToken))
                    throw new MediatorException("HovitaAccessTokenIsEmpty", (int)RsCodeType.ErrorInServiceProviderResponse);

                var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                var result = Result.Set(message, response);

                dispatcherMessage.EndPointResponse = result.ToSafeJson();

                TimeSpan? expireTimespan = null;
                var expireTime = !string.IsNullOrWhiteSpace(response.ExpiresIn) ? response.ExpiresIn.ToSafeInt() : dispatcherMessage.ApiOptions[MediatorConst.TokenExpireTime].ToSafeInt();
                if (expireTime > 0)
                    expireTimespan = TimeSpan.FromMilliseconds(expireTime);

                if (useCache && !string.IsNullOrWhiteSpace(response.AccessToken))
                    await cacheService.SetAsync(MediatorConst.HovitaTokenKeyName, result.ResultData.ToSafeJson(), expireTimespan);

                dispatcherMessage.SetExtraValue(MediatorConst.HovitaTokenKeyName, response.AccessToken);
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
                    await cacheService.ReleaseLock(MediatorConst.HovitaTokenKeyName);
            }
        }

        #region Private Methods

        private static void SetResultFromCache(DispatcherMessage dispatcherMessage, Message message, RedisData redisData)
        {
            var result = Result.Set(message, redisData);
            dispatcherMessage.EndPointResponse = result.ToSafeJson();
            dispatcherMessage.SetExtraValue(MediatorConst.HovitaTokenKeyName, result?.ResultData?.AccessToken);
            dispatcherMessage.IsPreMediationStep = true;
        }

        private static void SendRequest(DispatcherMessage dispatcherMessage)
        {
            var outputRequest = OutputRequest.Set(dispatcherMessage.ApiOptions[MediatorConst.GrantType], dispatcherMessage.ApiOptions[MediatorConst.ClientId], dispatcherMessage.ApiOptions[MediatorConst.ClientSecret]);
            dispatcherMessage.UrlEncodeParams = outputRequest;
            dispatcherMessage.ContentType = MediatorConst.UrlEncodedContentType;
            dispatcherMessage.HttpMethod = HttpMethodType.Post;
        }

        private static void CalculateHeaders(DispatcherMessage dispatcherMessage, string clientInfo)
        {
            var terminalId = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.TerminalIdValue);
            var headersKeyValues = new Dictionary<string, string>
            {
                { MediatorConst.TerminalId, terminalId},
                { MediatorConst.ClientInfo, clientInfo},
                { MediatorConst.ContentTypeKey, MediatorConst.UrlEncodedContentType },
            };

            HeadersHelper.AddHeaders(dispatcherMessage, headersKeyValues);
        }

        #endregion
    }
}