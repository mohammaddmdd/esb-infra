using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;

namespace Mediator.Infra.GlobalFunctions
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                new GlobalFuncHandler(dispatcherMessage, logger, requestManager, cacheService).Execute();
                dispatcherMessage.IsPreMediationStep = true;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                throw new MediatorException("Error in Mediator.Infra.GlobalFunctions", 0);
            }
        }
    }
}
