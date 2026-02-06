using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Ex.IranianRanking.AccountLogin.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.IranianRanking.AccountLogin.Shareds;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.IranianRanking.AccountLogin.Models.SubModels;

//ESBEX-2883
namespace Mediator.Ex.IranianRanking.AccountLogin
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            string redisLockKey = string.Empty;
            try
            {
                if (dispatcherMessage.ApiOptions[TokenConst.IsActiveCache].ToSafeBool())
                {
                    var cacheResult = await cacheService.GetKey<string>(TokenConst.RedisKey);

                    if (string.IsNullOrWhiteSpace(cacheResult))
                    {
                        await cacheService.GetLock(TokenConst.RedisKey);

                        cacheResult = await cacheService.GetKey<string>(TokenConst.RedisKey);
                        if (string.IsNullOrWhiteSpace(cacheResult))
                        {
                            redisLockKey = TokenConst.RedisKey;
                            CallEndPointService(dispatcherMessage, dispatcherMessage.ApiOptions[TokenConst.ClientId]);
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
                else
                    CallEndPointService(dispatcherMessage, dispatcherMessage.ApiOptions[TokenConst.ClientId]);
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
            var isActiveCache = dispatcherMessage.ApiOptions[TokenConst.IsActiveCache].ToSafeBool();
            try
            {
                if (string.IsNullOrEmpty(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("EndPointResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ?? throw new MediatorException("ResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                Result result;
                var successStatusCodes = dispatcherMessage.ApiOptions[TokenConst.SuccessStatus].SplitString(",").Select(long.Parse).ToList();
                if (successStatusCodes.Any(x => x == response.Status.GetValueOrDefault(0)) && !string.IsNullOrWhiteSpace(response.Data?.AccessToken))
                {
                    TimeSpan? expireTimespan = TimeSpan.FromMinutes(dispatcherMessage.ApiOptions[TokenConst.ExpireTime].ToSafeInt());

                    var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                    result = Result.Create(message, response);

                    if (isActiveCache)
                    {
                        var cache = CacheRedis.Set(response);
                        await cacheService.SetAsync(TokenConst.RedisKey, cache.ToJson(), expireTimespan);
                    }
                    dispatcherMessage.SetExtraValue(TokenConst.RedisKey, $"Bearer {response.Data.AccessToken}");
                }
                else
                {
                    var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.FailedResponseFromServiceProvider);
                    List<ErrorItem> errors = null;

                    if (response.MessageList != null && response.MessageList.Any())
                    {
                        if (response.MessageList.Count > 1)
                        {
                            var insideMessage = await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidData);
                            foreach (var error in response.MessageList)
                                errors.Add(new ErrorItem { Code = insideMessage.RsCode, Desc = error });
                        }
                        else
                        {
                            var responseMsg = response.MessageList.FirstOrDefault();

                            if (!string.IsNullOrWhiteSpace(responseMsg))
                                message.FaMessage = responseMsg;
                        }
                    }

                    result = Result.Create(message, errors);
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
                if (isActiveCache)
                    await cacheService.ReleaseLock(TokenConst.RedisKey);
            }
        }

        #region PrivateMethods

        private static void SetResultFromCach(DispatcherMessage dispatcherMessage, Message message, string response)
        {
            var cacheResult = response.JsonDeserialize<CacheRedis>();
            dispatcherMessage.SetExtraValue(TokenConst.RedisKey, $"Bearer {cacheResult.AccessToken}");
            var result = Result.Create(message, cacheResult);
            dispatcherMessage.EndPointResponse = result.ToSafeJson();
            dispatcherMessage.IsPreMediationStep = true;
            dispatcherMessage.ContentType = TokenConst.ResultContentType;
        }

        private static void CallEndPointService(DispatcherMessage dispatcherMessage, string clientId)
        {
            var outputRequest = OutputRequest.Create(clientId);
            dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
            dispatcherMessage.ContentType = TokenConst.RequestContentType;
            dispatcherMessage.HttpMethod = HttpMethodType.Post;
        }

        #endregion
    }
}
