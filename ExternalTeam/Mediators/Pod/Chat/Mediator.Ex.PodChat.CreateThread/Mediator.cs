using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.PodChat.CreateThread.Models;
using Mediator.Ex.PodChat.CreateThread.Shared;
using ServiceBus.ApiGateway.Core.Business.Models;
using Apache.NMS;

namespace Mediator.Ex.PodChat.CreateThread
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            string lockKey = string.Empty;
            try
            {
                var body = dispatcherMessage.GetExtraValue<string>($"REQUEST-{dispatcherMessage.GetMediatorName()}");
                if (string.IsNullOrEmpty(body))
                    body = dispatcherMessage.BodyBytes.ConvertToString();

                var inputRequest = body.JsonDeserialize<InputRequest>();
                inputRequest.Validate();

                var cacheEnable = dispatcherMessage.ApiOptions["Ex-PodCreateThread-CacheEnable"].ToSafeBool();

                if (cacheEnable)
                {
                    var redisKeyMapByBotDic = dispatcherMessage.ApiOptions["Ex-PodCreateThread-MapBotIdByName"].SplitString(",")
                                           .Select(map => map.SplitString(":"))
                                           .ToDictionary(key => key[0], value => value[1]);

                    if (!string.IsNullOrEmpty(inputRequest.BotId))
                    {
                        if (redisKeyMapByBotDic != null && redisKeyMapByBotDic.Any() && redisKeyMapByBotDic.TryGetValue(inputRequest.BotId, out var keyName))
                            inputRequest.BotName = keyName;
                    }
                    else
                    {
                        var botKeyValue = redisKeyMapByBotDic.FirstOrDefault(s => s.Value.Equals(inputRequest.BotName, StringComparison.OrdinalIgnoreCase));
                        if (string.IsNullOrEmpty(botKeyValue.Key))
                            throw new MediatorException("BotNameInvalid", (int)RsCodeType.WrongInputParameters);
                        inputRequest.BotName = botKeyValue.Value;
                        inputRequest.BotId = botKeyValue.Key;
                    }

                    if (dispatcherMessage.StaticValues.TryGetValue($"ValidBots:{dispatcherMessage.Client.ApiKey}", out var value) && !string.IsNullOrEmpty(value))
                    {
                        var clientValidBots = value.SplitString(",");
                        if (clientValidBots != null && clientValidBots.Any())
                        {
                            if (!clientValidBots.Any(a => a.Equals(inputRequest.BotName, StringComparison.OrdinalIgnoreCase)))
                                throw new MediatorException($"BotNameUnauthorizeForClient:{inputRequest.BotName}", (int)RsCodeType.WrongInputParameters);
                        }
                    }

                    if (!string.IsNullOrEmpty(inputRequest.BotName) && inputRequest.BotName.Equals("BANKPASARGADOFFICIAL", StringComparison.OrdinalIgnoreCase))
                        inputRequest.BotName = string.Empty;

                    var redisKey = $@"PodThread:Contact:{inputRequest.ContactType}:{(string.IsNullOrEmpty(inputRequest.BotName) ? string.Empty : $"{inputRequest.BotName}:")}Type:{inputRequest.IdentityType}:{inputRequest.Identities[0]}";
                    dispatcherMessage.SetExtraValue("RedisKeyThread", redisKey);
                    var cacheResult = await requestManager.GetCachedRequest(redisKey);

                    if (string.IsNullOrEmpty(cacheResult?.Response))
                    {
                        lockKey = $@"PodThreadLock:Contact:{inputRequest.ContactType}:{(string.IsNullOrEmpty(inputRequest.BotName) ? string.Empty : $"{inputRequest.BotName}:")}Type:{inputRequest.IdentityType}:{inputRequest.Identities[0]}";
                        await cacheService.GetLock(lockKey);
                        cacheResult = await requestManager.GetCachedRequest(redisKey);
                        if (string.IsNullOrEmpty(cacheResult?.Response))
                        {
                            dispatcherMessage.SetExtraValue("RedisLockKeyShare", lockKey);
                            CalculateRequest(dispatcherMessage, inputRequest, cacheEnable, logger);
                            return;
                        }
                        else
                            await cacheService.ReleaseLock(lockKey);
                    }
                    logger.MediatorInFlowData($@"PodChatThread GetThreadFromCache:{inputRequest.ContactType}");
                    CalculateResponseFromCache(dispatcherMessage, await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult), cacheResult);
                }
                else
                    CalculateRequest(dispatcherMessage, inputRequest, cacheEnable, logger);

                logger.MediatorInFlowData($@"PodChatThread RequestCreateThread:{inputRequest.ContactType} botName:{inputRequest.BotName ?? "bot.pasargad"}");
                dispatcherMessage.SetExtraValue("ContactType", inputRequest.ContactType);
                dispatcherMessage.SetExtraValue("BotName", inputRequest.BotName ?? "bot.pasargad");
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);

                if (!string.IsNullOrEmpty(lockKey))
                    await cacheService.ReleaseLock(lockKey);

                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var cacheEnable = dispatcherMessage.ApiOptions["Ex-PodCreateThread-CacheEnable"].ToSafeBool();
                var contactType = dispatcherMessage.GetExtraValue<string>("ContactType");
                var botName = dispatcherMessage.GetExtraValue<string>("BotName");

                if (string.IsNullOrEmpty(dispatcherMessage.EndPointResponse))
                    throw new MediatorException($@"PodChatThread CreateThreadNullRes {contactType} botName:{botName}", (int)RsCodeType.UnknownError);

                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>()?.Content.JsonDeserialize<PodContentWrapper>();

                if (response == null)
                    throw new MediatorException($@"PodChatThread CreateThreadNullResAfterDeserialize {contactType} botName:{botName}", (int)RsCodeType.UnknownError);

                Message message;
                if (response.SubjectId != null && response.SubjectId != 0)
                {
                    if (cacheEnable)
                    {
                        await requestManager.SetRequestCache(new EsbCacheItemModel
                        {
                            CacheKey = dispatcherMessage.GetExtraValue<string>("RedisKeyThread"),
                            ExpireTime = TimeSpan.FromDays(dispatcherMessage.ApiOptions["Ex-PodCreateThread-ResponseExpireTime"].ToSafeInt()),
                            RequestId = dispatcherMessage.RequestId,
                            EsbCacheItem = new EsbCacheItem
                            {
                                Response = dispatcherMessage.EndPointResponse,
                                CacheDateTime = DateTime.Now,
                                Content_Type = "application/json",
                                StatusCode = System.Net.HttpStatusCode.OK
                            }
                        }, dispatcherMessage);
                    }
                    logger.MediatorOutFlowData($@"PodChatThread GetSuccessThreadService:{contactType} botName:{botName} ActiveCache:{cacheEnable}");
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                }
                else
                {
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.UnknownError);
                    logger.MediatorOutFlowData($@"PodChatThread GetFailedThreadService:{contactType}  botName:{botName} ActiveCache:{cacheEnable}");
                }

                dispatcherMessage.EndPointResponse = Result.Create(message, response).ToJson();
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.SetExtraValue($"RESPONSE-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse);
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
            finally
            {
                var lockKey = dispatcherMessage.GetExtraValue<string>("RedisLockKeyShare");
                if (!string.IsNullOrEmpty(lockKey))
                    await cacheService.ReleaseLock(lockKey);
            }
        }

        #region PrivateMethods

        private void CalculateRequest(DispatcherMessage dispatcherMessage, InputRequest inputRequest, bool cacheEnable, ILogger logger)
        {
            dispatcherMessage.RequestMode = ProxyReqKind.QueueRequest;
            var qNameIn = dispatcherMessage.ApiOptions["QueueNameIn"];
            var qNameOut = dispatcherMessage.ApiOptions["QueueNameOut"];
            var mqUser = dispatcherMessage.ApiOptions["PodChatActiveMqUserName"];
            var mqPass = dispatcherMessage.ApiOptions["PodChatActiveMqPassword"];

            if (dispatcherMessage.StaticValues.TryGetValue("QueueNameIn", out var qNameInStatic) && !string.IsNullOrEmpty(qNameInStatic))
                qNameIn = qNameInStatic;

            if (dispatcherMessage.StaticValues.TryGetValue("QueueNameOut", out var qNameOutStatic) && !string.IsNullOrEmpty(qNameOutStatic))
                qNameOut = qNameOutStatic;

            if (dispatcherMessage.StaticValues.TryGetValue("PodChatActiveMqUserName", out var mqUserStatic) && !string.IsNullOrEmpty(mqUserStatic))
                mqUser = mqUserStatic;

            if (dispatcherMessage.StaticValues.TryGetValue("PodChatActiveMqPassword", out var mqPassStatic) && !string.IsNullOrEmpty(mqPassStatic))
                mqPass = mqPassStatic;

            var deliveryMode = (dispatcherMessage.ApiOptions.TryGetValue("PodActiveMqDeliveryMode", out var exDeliveryMode) && !string.IsNullOrWhiteSpace(exDeliveryMode))
                  ? exDeliveryMode == "Persistent" ? MsgDeliveryMode.Persistent : MsgDeliveryMode.NonPersistent : MsgDeliveryMode.NonPersistent;

            var outputRequest = OutputRequrst.Create(
                inputRequest,
                dispatcherMessage.StaticValues["FirstWrapperType"].ToSafeInt(),
                dispatcherMessage.ApiOptions["PodNotifChatPeerName"],
                dispatcherMessage.ApiOptions["PodNotifChatQueueTTL"].ToSafeLong(),
                dispatcherMessage.StaticValues["ThirdWrapperTokenIssuer"].ToSafeInt(),
                dispatcherMessage.StaticValues["ThirdWrapperTypeCreateThread"].ToSafeInt(),
                dispatcherMessage.StaticValues["FourtWrapperType"].ToSafeInt());

            dispatcherMessage.QueueRequest = ExternalQueueRequestModel.Create(
             requestId: dispatcherMessage.RequestId,
             connectionName: dispatcherMessage.StaticValues["ConnectionName"],
             connectionUriString: dispatcherMessage.GetEndPoint(),
             content: outputRequest.ToJson().ConvertToBytes(),
             writeQueue: qNameIn,
             readQueue: qNameOut,
             isAsync: false,
             requestTimeout: dispatcherMessage.GetRequestTimeout(),
             consumerListenerIsActive: true,
             readWriteMode: QueueRequestReadWrite.ByteMessage,
             acknowledgementMode: AcknowledgementMode.AutoAcknowledge,
             username: mqUser,
             password: mqPass,
             extraData: "IsPod",
             deliveryMode: deliveryMode);

            dispatcherMessage.QueueRequest.properties = new List<Tuple<ActiveMqPropertyType, string, object>>();

            logger.MediatorInFlowData($@"PodChatThread ThreadServiceCall:{inputRequest.ContactType} ActiveCache:{cacheEnable}");
        }

        private void CalculateResponseFromCache(DispatcherMessage dispatcherMessage, Message message, EsbCacheItem cache)
        {
            var response = cache.Response?.JsonDeserialize<Response>()?.Content.JsonDeserialize<PodContentWrapper>();
            dispatcherMessage.EndPointResponse = Result.Create(message, response).ToJson();
            dispatcherMessage.ContentType = "application/json";
            dispatcherMessage.SetExtraValue($"RESPONSE-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse);
            dispatcherMessage.IsPreMediationStep = true;
        }

        #endregion
    }
}
