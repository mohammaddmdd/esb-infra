using Mediator.In.Core.TransferMoney.End.Models;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.Core.TransferMoney.End
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            dispatcherMessage.IsPreMediationStep = true;
            try
            {
                var response = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.CORE.ISSUEDOCUMENT");
                var serializedResult = response.JsonDeserialize<ResponseModel>();

                dispatcherMessage.EndPointResponse = ResultModel.Set(serializedResult);
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

    }
}