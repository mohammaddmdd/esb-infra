using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using Mediator.In.External.Pichak.CancelCheque.End.Models;
using System.Threading.Tasks;

namespace Mediator.In.External.Pichak.CancelCheque.End
{
    class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var endpointResponse = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.PICHAK.CANCELCHEQUE");
               
                var pureResultModel = endpointResponse.JsonDeserialize<PureResultModel>();
                dispatcherMessage.EndPointResponse = ResultModel.Set(pureResultModel);
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException("InFlowException", 0);
            }
        }
 
    }
}
