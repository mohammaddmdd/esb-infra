using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Linq;
using Mediator.In.Core.GetIbanByDepositNumber.End.Models;

namespace Mediator.In.Core.GetIbanByDepositNumber.End
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var podResponse = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.EX.POD.INQUIRYPODACCOUNT").JsonDeserialize<PodResponseModel>();

                dispatcherMessage.EndPointResponse = podResponse.IsSuccess ? ResultModel.Set(true, podResponse.Message, podResponse.RsCode, podResponse) : ResultModel.Set(false, podResponse.Message, podResponse.RsCode);
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("InflowException", ex);
                throw new MediatorException("InflowException", 0);
            }
        }
    }
}
