using System;
using Apache.NMS;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Ex.PodChat.CreateThread.Mock.Models;
using Mediator.Ex.PodChat.CreateThread.Mock.Shared;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Ex.PodChat.CreateThread.Mock
{
    public class Mediator : ISingleFlowMediator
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
                    var redisKey = $@"PodThread:Contact:{inputRequest.ContactType}:Type:{inputRequest.IdentityType}:{inputRequest.Identities[0]}";

                    dispatcherMessage.SetExtraValue("RedisKeyThread", redisKey);
                    var cacheResult = await requestManager.GetCachedRequest(redisKey);

                    if (string.IsNullOrEmpty(cacheResult?.Response))
                    {
                        lockKey = $@"PodThreadLock:Contact:{inputRequest.ContactType}:Type:{inputRequest.IdentityType}:{inputRequest.Identities[0]}";
                        await cacheService.GetLock(lockKey);
                        cacheResult = await requestManager.GetCachedRequest(redisKey);
                        if (string.IsNullOrEmpty(cacheResult?.Response))
                        {
                            dispatcherMessage.SetExtraValue("RedisLockKeyShare", lockKey);
                            CalculateRequest(dispatcherMessage, inputRequest);
                            return;
                        }
                        else                        
                            await cacheService.ReleaseLock(lockKey);                        
                    }

                    CalculateResponseFromCache(dispatcherMessage, await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult), cacheResult);
                }
                else
                    CalculateRequest(dispatcherMessage, inputRequest);
                dispatcherMessage.IsPreMediationStep = true;
                var endPointResponse = dispatcherMessage.StaticValues["Ex-CreateThreadMockResponse-EndpointResponse"];
                dispatcherMessage.SetExtraValue($"RESPONSE-MEDIATOR.EX.PODCHAT.CREATETHREAD", endPointResponse);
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

                if (string.IsNullOrEmpty(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("CreateThreadNullRes", (int)RsCodeType.UnknownError);

                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>()?.Content.JsonDeserialize<PodContentWrapper>();

                if (response == null)
                    throw new MediatorException("CreateThreadNullResAfterDeserialize", (int)RsCodeType.UnknownError);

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
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                }
                else
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.UnknownError);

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

        private void CalculateRequest(DispatcherMessage dispatcherMessage, InputRequest inputRequest)
        {
            dispatcherMessage.RequestMode = ProxyReqKind.QueueRequest;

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
             writeQueue: dispatcherMessage.ApiOptions["QueueNameIn"],
             readQueue: dispatcherMessage.ApiOptions["QueueNameOut"],
             isAsync: false,
             requestTimeout: dispatcherMessage.GetRequestTimeout(),
             consumerListenerIsActive: true,
             readWriteMode: QueueRequestReadWrite.ByteMessage,
             acknowledgementMode: AcknowledgementMode.AutoAcknowledge,
             username: dispatcherMessage.ApiOptions["PodChatActiveMqUserName"],
             password: dispatcherMessage.ApiOptions["PodChatActiveMqPassword"],
             extraData: "IsPod"
             );
            dispatcherMessage.QueueRequest.properties = new List<Tuple<ActiveMqPropertyType, string, object>>();
        }

        private void CalculateResponseFromCache(DispatcherMessage dispatcherMessage,Message message, EsbCacheItem cache)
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
