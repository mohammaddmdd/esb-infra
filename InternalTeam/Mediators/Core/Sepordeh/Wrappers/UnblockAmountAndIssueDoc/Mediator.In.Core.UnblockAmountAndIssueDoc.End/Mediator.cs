using Mediator.In.Core.UnblockAmountAndIssueDoc.End.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;

namespace Mediator.In.Core.UnblockAmountAndIssueDoc.End
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var responseIssueDoc = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.CORE.ISSUEDOCUMENT").JsonDeserialize<ResultDataModelIssueDocument>();
                var responseUnblock = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.UNBLOCKDEPOSITAMOUNT").JsonDeserialize<ResultDataModelUnblockDepositeAmount>();
                dispatcherMessage.EndPointResponse = ResultModel.Create(responseIssueDoc, responseUnblock);
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch("InFlowException", exception);
                throw new MediatorException("InFlowException", 0);
            }
        }
       
    }
}
