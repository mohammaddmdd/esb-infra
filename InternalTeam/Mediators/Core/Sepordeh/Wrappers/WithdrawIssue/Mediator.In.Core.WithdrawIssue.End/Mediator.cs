using Mediator.In.Core.WithdrawIssue.End.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.Core.WithdrawIssue.End
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dispatcherMessage.IsPreMediationStep = true;
                var issueDocumentExtraValue = dispatcherMessage.GetExtraValue<string>("Response-Mediator.Core.IssueDocument".ToUpper());
                if (string.IsNullOrEmpty(issueDocumentExtraValue))
                {
                    throw new MediatorException("IssueDocument ExtraValue is null.", 0);
                }
                var issueDocumentResponseModel = issueDocumentExtraValue.JsonDeserialize<IssueDocumentResponseModel>();
                dispatcherMessage.EndPointResponse = ResultModel.Create(issueDocumentResponseModel);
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
