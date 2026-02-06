using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.In.Core.CashingCheque.IssueDoc.Order.Models;

namespace Mediator.Ex.In.Core.CashingCheque.IssueDoc.Order;

public class Mediator : ISingleFlowMediator
{
    public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
    {
        try
        {
            var inputRequest = (dispatcherMessage.BodyBytes.ConvertToString()?.JsonDeserialize<InputRequest>()) ?? throw new MediatorException("InputRequestIsNull", 1038);
            dispatcherMessage.SetExtraValue("IssueModel", inputRequest.IssueDoc.ToSafeJson());

            inputRequest.Cheque.Edit(inputRequest.IssueDoc);
            dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.IN.CORE.CASHINGCHEQUE", inputRequest.Cheque.ToSafeJson());

            dispatcherMessage.IsPreMediationStep = true;
        }
        catch (MediatorException)
        {
            throw;
        }
        catch (Exception ex)
        {
            logger.MediatorInFlowCatch(ex.Message, ex);
            throw new MediatorException(ex.Message, 300);
        }
    }
}
