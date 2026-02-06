using Mediator.Proxy.QueueCallEsb.Result.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;

namespace Mediator.Proxy.QueueCallEsb.Result
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var queueResult = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.PROXY.QUEUECALLESB")?.JsonDeserialize<InputRequest>();

                if (queueResult == null)
                    throw new MediatorException("QueueResultIsNull", 0);

                if (queueResult?.Body == null)
                    throw new MediatorException("QueueResultBodyIsNull", 0);

                dispatcherMessage.EndPointResponse = queueResult.Body;
                dispatcherMessage.StatusCode = queueResult.StatusCode;
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException ex)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}