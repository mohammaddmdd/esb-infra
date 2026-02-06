using Mediator.In.CIF.TransferInternalSepahAccountsWithDubbing.End.Helpers;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;


namespace Mediator.In.CIF.TransferInternalSepahAccountsWithDubbing.End
{
    public class Mediator : CommonHelper, ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                string jsonDataFromAnotherMediator = dispatcherMessage.GetExtraValue<string>("BillPaymentResult");
                string sepahResult = await CreateResult(requestManager, jsonDataFromAnotherMediator);

                dispatcherMessage.ContentType = "text/xml; charset=utf-8";
                dispatcherMessage.EndPointResponse = sepahResult;

            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("Mediator.In.CIF.TransferInternalSepahAccountsWithDubbing.End failed.", ex);
                dispatcherMessage.EndPointResponse = GetBadResponseString(ex.Message, "UNSUCCESSFUL");
                dispatcherMessage.FlowState = false;
            }
        }
    }
}
