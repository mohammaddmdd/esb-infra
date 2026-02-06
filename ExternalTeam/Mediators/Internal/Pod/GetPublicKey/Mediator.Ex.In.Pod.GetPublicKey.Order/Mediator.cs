using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Mediator.Ex.In.Pod.GetPublicKey.Order.Models;
using Mediator.Ex.In.Pod.GetPublicKey.Order.Shared;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.In.Pod.GetPublicKey.Order
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                inputRequest.Validate();
                bool notInCache = true;
                var redisKey = $@"PodNotUser:Type:{inputRequest.IdentityType}:{inputRequest.Identities[0]}";
                var isActiveCache = dispatcherMessage.ApiOptions["EnableCacheCheckUserPodChat"].ToSafeBool();
                if (isActiveCache)
                    notInCache = string.IsNullOrEmpty(await cacheService.GetKey<string>(redisKey));

                if (notInCache)
                {
                    var outputRequest = OutputRequest.Set(inputRequest);
                    dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.IN.POD.GETPUBLICKEY", outputRequest.ToJson());
                    dispatcherMessage.IsPreMediationStep = true;
                    logger.MediatorInFlowData($@"CheckPodUserThreadChat NotPodUserInCacheActiveCache:{isActiveCache} key:{redisKey}");
                }
                else
                {
                    logger.MediatorInFlowData($@"CheckPodUserThreadChat NotPodUserFromCache key:{redisKey}");
                    var message = await requestManager.GetResultMessageByRsCode(1019);
                    dispatcherMessage.EndPointResponse = Result.Create(message).ToSafeJson();
                    dispatcherMessage.ContentType = "application/json";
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
