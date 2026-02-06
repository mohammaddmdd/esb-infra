using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Infra.Fraud.Start
{
    public class Mediator : ISingleFlowMediator
    {
        public class Req
        {

            public string srcAccountNumber { get; set; }
            public string CustomerNumber { get; set; }
        }
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var request = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<Req>();
            if (request.CustomerNumber != null && request.CustomerNumber.Any())
                dispatcherMessage.MediatorIndex += 2;
            else
                dispatcherMessage.SetExtraValue("DepositNumberOrIBAN", request.srcAccountNumber);

            dispatcherMessage.IsPreMediationStep = true;
        }
    }
}