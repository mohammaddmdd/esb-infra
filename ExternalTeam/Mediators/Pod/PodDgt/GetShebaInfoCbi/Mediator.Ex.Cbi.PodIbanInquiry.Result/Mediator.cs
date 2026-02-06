using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using Mediator.Ex.Cbi.PodIbanInquiry.Result.Models;

namespace Mediator.Ex.Cbi.PodIbanInquiry.Result
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {                
                var podResponse = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.DGT.PODDGT.GETSHEBAINFO").JsonDeserialize<PodResponse>();
                var originalKey = dispatcherMessage.GetExtraValue<string>("OriginalKey");                

                dispatcherMessage.EndPointResponse =EsbResult.Create(podResponse, originalKey).ToJson();
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.FlowState = false;
            }
            catch (MediatorException)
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
