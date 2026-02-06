using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.In.Pod.GetPublicKey.SmsByQueue.Result.Models;
using Mediator.Ex.In.Pod.GetPublicKey.SmsByQueue.Result.Shared;

namespace Mediator.Ex.In.Pod.GetPublicKey.SmsByQueue.Result
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                inputRequest.Validate();

                var internalInputbody = dispatcherMessage.GetExtraValue<string>($@"{SmsByQueueResultConst.Response}-{SmsByQueueResultConst.GetPublicKeyMediatorName}");
                var internalInput = internalInputbody.JsonDeserialize<InputRequestInternal>();

                if (internalInput.IsSuccess)
                {
                    var clientIds = dispatcherMessage.ApiOptions[SmsByQueueResultConst.ShareKeyIdClientIds].SplitString(",").ToList();
                    var intenalResponse = internalInput.ResultData.First();
                    var outputRequest = OutputRequest.Set(intenalResponse, clientIds);
                    dispatcherMessage.SetExtraValue($"{SmsByQueueResultConst.Response}-{dispatcherMessage.GetMediatorName()}", outputRequest.ToJson());
                    dispatcherMessage.SetExtraValue($"{SmsByQueueResultConst.Request}-{SmsByQueueResultConst.ShareKeyIdMediatorName}", outputRequest.ToJson());
                    dispatcherMessage.IsPreMediationStep = true;
                }
                else
                {
                    if (dispatcherMessage.ApiOptions[SmsByQueueResultConst.EnableCacheCheckUserPodChat].ToSafeBool())
                    {
                        var redisKey = $@"PodNotUser:Type:{inputRequest.IdentityType}:{inputRequest.Identities[0]}";
                        var PodLock = $@"PodNotUserLock:Type:{inputRequest.IdentityType}:{inputRequest.Identities[0]}";
                        var notPodUser = await cacheService.GetKey<string>(redisKey);
                        if (string.IsNullOrEmpty(notPodUser))
                        {
                            try
                            {
                                await cacheService.GetLock(PodLock);
                                notPodUser = await cacheService.GetKey<string>(redisKey);
                                if (string.IsNullOrEmpty(notPodUser))
                                    await cacheService.SetAsync(redisKey, "0", TimeSpan.FromMinutes(dispatcherMessage.ApiOptions[SmsByQueueResultConst.NotUserExpireTime].ToSafeInt()));
                            }
                            catch (Exception)
                            {
                                throw;
                            }
                            finally
                            {
                                await cacheService.ReleaseLock(PodLock);
                            }
                        }
                    }
                    dispatcherMessage.EndPointResponse = internalInputbody;
                    dispatcherMessage.ContentType = SmsByQueueResultConst.JsonContentType;
                }
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }
    }
}
