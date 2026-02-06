using System;
using System.Net;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Mediator.Ex.Topup.Ebtekar.Token.Models;
using Mediator.Ex.Topup.Ebtekar.Token.Shareds;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.Ex.Topup.Ebtekar.Token.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Ex.Topup.Ebtekar.Token
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            string redisLockKey = string.Empty;
            try
            {
                var cacheResult = await cacheService.GetKey<string>(TokenConst.RedisKey);

                if (string.IsNullOrWhiteSpace(cacheResult))
                {
                    await cacheService.GetLock(TokenConst.RedisKey);

                    cacheResult = await cacheService.GetKey<string>(TokenConst.RedisKey);
                    if (string.IsNullOrWhiteSpace(cacheResult))
                    {
                        redisLockKey = TokenConst.RedisKey;
                        dispatcherMessage.UrlEncodeParams = new List<KeyValuePair<string, string>>
                        {
                           new KeyValuePair<string, string>("grant_type", dispatcherMessage.ApiOptions[TokenConst.GrantType]),
                           new KeyValuePair<string, string>("username", dispatcherMessage.ApiOptions[TokenConst.UserName]),
                           new KeyValuePair<string, string>("password", dispatcherMessage.ApiOptions[TokenConst.Password]),
                           new KeyValuePair<string, string>("client_id", dispatcherMessage.ApiOptions[TokenConst.ClientId])
                        };
                        dispatcherMessage.ContentType = TokenConst.RequestContentType;
                        dispatcherMessage.HttpMethod = HttpMethodType.Post;
                    }
                    else
                    {
                        var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                        SetResultFromCach(dispatcherMessage, message, cacheResult);
                        await cacheService.ReleaseLock(redisLockKey);
                    }
                }
                else
                {
                    var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                    SetResultFromCach(dispatcherMessage, message, cacheResult);
                }
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                if (!string.IsNullOrWhiteSpace(redisLockKey))
                    await cacheService.ReleaseLock(redisLockKey);
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();

                if (response == null)
                    throw new MediatorException("ResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                Result result;
                if (dispatcherMessage.StatusCode == HttpStatusCode.OK)
                {
                    TimeSpan? expireTimespan = TimeSpan.FromSeconds(response.Expires_in);
                    var reduceTime = dispatcherMessage.ApiOptions[TokenConst.ExpireTime].ToSafeInt();
                    if (reduceTime > 0)
                        expireTimespan -= TimeSpan.FromMinutes(reduceTime);

                    var cache = CacheRedis.Set(response);
                    await cacheService.SetAsync(TokenConst.RedisKey, cache.ToJson(), expireTimespan);
                    var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                    result = Result.Create(message, response);

                    dispatcherMessage.SetExtraValue(TokenConst.RedisKey, $"{response.Token_type} {response.Access_token}");
                }
                else
                {
                    var message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(TokenConst.SourceName, response?.Error);

                    if (!string.IsNullOrWhiteSpace(response?.Error_description))
                        message.FaMessage = response.Error_description;
                    
                    result = Result.Create(message);

                    dispatcherMessage.FlowState = false;
                }

                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = TokenConst.ResultContentType;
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
                await cacheService.ReleaseLock(TokenConst.RedisKey);
            }
        }

        #region PrivateMethods

        private void SetResultFromCach(DispatcherMessage dispatcherMessage, Message message, string response)
        {
            var cacheResult = response.JsonDeserialize<CacheRedis>();
            dispatcherMessage.SetExtraValue(TokenConst.RedisKey, $"{cacheResult.Token_type} {cacheResult.Access_token}");
            var result = Result.Create(message, cacheResult);
            dispatcherMessage.EndPointResponse = result.ToSafeJson();
            dispatcherMessage.IsPreMediationStep = true;
            dispatcherMessage.ContentType = TokenConst.ResultContentType;
        }

        #endregion
    }
}
