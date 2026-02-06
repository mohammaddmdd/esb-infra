using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Infra.MessageQueue;
using System;
using System.Threading.Tasks;

namespace Mediator.Ex.EventBus.Order
{
    public class Mediator : IEventWrapperMediator
    {
        public async Task MediateInflow(KafkaMessageModel messageModel, RequestResponseModel requestResponseModel, IRequestManager requestManager, ILogger logger, IBackendCacheService cacheService)
        {
            try
            {
                logger.LogInformation($"String Body Is:  " + messageModel.ToString());
                logger.LogInformation($"Json Body Is: " + messageModel.ToJson());
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutflow(KafkaMessageModel messageModel, RequestResponseModel requestResponse, IRequestManager requestManager, ILogger logger, IBackendCacheService cacheService)
        {
            logger.LogDebug("EndOfProcessTest", messageModel.Response); 

        }
    }
}