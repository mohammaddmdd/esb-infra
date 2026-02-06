using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Infra.MessageQueue;
using System;
using System.Threading.Tasks;

namespace Mediator.Test.EventBusWrapper
{
    public class Mediator : IEventWrapperMediator
    {
        public async Task MediateInflow(KafkaMessageModel messageModel, IRequestManager requestManager, ILogger logger, IBackendCacheService cacheService)
        {

            logger.LogInformation($"String Body Is:  " + messageModel.ToString());
            logger.LogInformation($"Json Body Is: " + messageModel.ToJson());
        }

        public async Task MediateOutflow(KafkaMessageModel messageModel, IRequestManager requestManager, ILogger logger, IBackendCacheService cacheService)
        {
            try
            {
                logger.LogInformation($"there is a repone: {messageModel.Response}");
                await requestManager.PublishEventMessage("localhost:9092", "Demo1", messageModel.Response,"","");
            }
            catch (Exception ex)
            {

                //throw;
            }

        }
    }
}
