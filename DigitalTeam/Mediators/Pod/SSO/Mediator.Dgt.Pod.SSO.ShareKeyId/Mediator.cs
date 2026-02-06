using Mediator.Dgt.Pod.SSO.ShareKeyId.Models;
using Mediator.Dgt.Pod.SSO.ShareKeyId.Shared;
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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using HeaderHelper = Mediator.Dgt.Pod.SSO.ShareKeyId.Helpers.HeaderHelper;

namespace Mediator.Dgt.Pod.SSO.ShareKeyId
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            string lockKey = String.Empty;
            try
            {
                var requestFromStep = dispatcherMessage.GetExtraValue<string>($"{ConstVariables.PrefixRequest}-{dispatcherMessage.GetMediatorName()}");
                var inputRequest = string.IsNullOrWhiteSpace(requestFromStep) ?
                        dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>() :
                        requestFromStep.JsonDeserialize<InputRequest>();

                inputRequest.ValidateClientIdsCount();
                var cachedData = new Response();
                EsbCacheItem cacheResult = null;

                var redisKey = $"{ConstVariables.PodPublicKeyShare}:{inputRequest.KeyId}";
                dispatcherMessage.SetExtraValue(ConstVariables.PodRedisKeyShare, redisKey);
                cacheResult = await requestManager.GetCachedRequest(redisKey);

                if (string.IsNullOrEmpty(cacheResult?.Response))
                {
                    lockKey = $"{ConstVariables.PodLock}{inputRequest.KeyId}";
                    dispatcherMessage.SetExtraValue(ConstVariables.PodRedisShareKeyLockKey, lockKey);

                    await cacheService.GetLock(lockKey);
                    cacheResult = await requestManager.GetCachedRequest(redisKey);
                    if (!string.IsNullOrEmpty(cacheResult?.Response))
                    {
                        cachedData = cacheResult.Response.JsonDeserialize<Response>();
                        await cacheService.ReleaseLock(lockKey);
                    }
                }
                else
                    cachedData = cacheResult.Response.JsonDeserialize<Response>();

                List<string> outputRequestClientIds = new List<string>();
                var cachedSharedClients = cachedData?.ShareClients?.Select(e => e.ClientId).ToList();
                if (!(cachedSharedClients == null) && cachedSharedClients.Any())
                    outputRequestClientIds = inputRequest.ClientIds.Except(cachedSharedClients, StringComparer.Ordinal).ToList();
                else
                    outputRequestClientIds = inputRequest.ClientIds;

                if (outputRequestClientIds.Any())
                {
                    var requestHeaders = new Dictionary<string, string>
                        {
                            { ConstVariables.KeyAuthorization,$"Bearer {dispatcherMessage.ApiOptions[ConstVariables.ValueAuthorization]}"},
                            { ConstVariables.KeyAcceptLanguage,dispatcherMessage.ApiOptions[ConstVariables.ValueAcceptLanguage] }
                        };

                    HeaderHelper.AddOrUpdateRange(requestHeaders, dispatcherMessage);
                    dispatcherMessage.HttpMethod = HttpMethodType.Put;
                    dispatcherMessage.ContentType = ConstVariables.ContentTypeUrlEncoded;
                    dispatcherMessage.EndPointModel.EndPointUri += $"/{inputRequest.KeyId}/share";
                    dispatcherMessage.UrlEncodeParams = outputRequestClientIds?.Select(OutputRequest.Create).ToList();
                }
                else
                {
                    var message = await requestManager.GetResultMessageByRsCode((int)RsCodes.SuccessResult);
                    await SetEndPointResponse(dispatcherMessage, message, cachedData, logger);
                }
            }
            catch (MediatorException)
            {
                await cacheService.ReleaseLock(lockKey);
                throw;
            }
            catch (Exception ex)
            {
                await cacheService.ReleaseLock(lockKey);
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodes.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException(ConstVariables.MediatorExceptionShareKeyIsNull, (int)RsCodes.UnknownError);

                var message = (dispatcherMessage.StatusCode == HttpStatusCode.OK) ?
                    await requestManager.GetResultMessageByRsCode((int)RsCodes.SuccessResult)
                    : await requestManager.GetThirdPartyResultMessages(ConstVariables.PodSsoShareSource, ((int)dispatcherMessage.StatusCode).ToSafeString());

                var duplicateCodes = dispatcherMessage.StaticValues[ConstVariables.KeyShareKeyIdDuplicateCodes].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                if (duplicateCodes.Contains(((int)dispatcherMessage.StatusCode).ToSafeString()))
                    message.FaMessage = response.ErrorDescription.ToSafeString();

                if (message.RsCode == (int)RsCodes.UnknownError && !string.IsNullOrWhiteSpace(response?.ErrorDescription))
                    message.FaMessage = response.ErrorDescription;

                if (message.RsCode == (int)RsCodes.SuccessResult)
                {
                    var expireDate = response.ExpireTime.GetValueOrDefault(0) - ((long)(DateTime.Now - new DateTime(1970, 1, 1)).TotalMilliseconds);
                    var podRedisKeyShare = dispatcherMessage.GetExtraValue<string>(ConstVariables.PodRedisKeyShare);
                    await requestManager.SetRequestCache(new EsbCacheItemModel
                    {
                        CacheKey = podRedisKeyShare,
                        ExpireTime = TimeSpan.FromMilliseconds(expireDate),
                        EsbCacheItem = new EsbCacheItem
                        {
                            Response = dispatcherMessage.EndPointResponse,
                            CacheDateTime = DateTime.Now,
                            Content_Type = ConstVariables.ContetTypeApplicationJson,
                            StatusCode = System.Net.HttpStatusCode.OK
                        }
                    },
                    dispatcherMessage);
                }

                await SetEndPointResponse(dispatcherMessage, message, response, logger);
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodes.UnknownError);
            }
            finally
            {
                await cacheService.ReleaseLock(dispatcherMessage.GetExtraValue<string>(ConstVariables.PodRedisShareKeyLockKey));
            }
        }

        public async Task SetEndPointResponse(DispatcherMessage dispatcherMessage, Message message, Response response, ILogger logger)
        {
            var podResultMessage = dispatcherMessage.ApiOptions[ConstVariables.ValueAcceptLanguage].ToLower() == ConstVariables.FaLanguage ? message.FaMessage : message.EnMessage;
            dispatcherMessage.EndPointResponse = Result.Create(message, response, logger, podResultMessage).ToSafeJson();
            dispatcherMessage.SetExtraValue($"{ConstVariables.PrefixResponse}-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse);
            dispatcherMessage.ContentType = ConstVariables.ContetTypeApplicationJson;
        }
    }
}
