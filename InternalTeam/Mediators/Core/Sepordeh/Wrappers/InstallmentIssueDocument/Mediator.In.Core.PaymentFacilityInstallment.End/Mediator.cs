using Mediator.In.Core.PaymentFacilityInstallment.End.Models;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;


namespace Mediator.In.Core.PaymentFacilityInstallment.End
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var issueDocumentResponse = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.CORE.ISSUEDOCUMENT");
                ResultIssueDocument issueDocModel;

                if (!string.IsNullOrEmpty(issueDocumentResponse))
                {
                    issueDocModel = issueDocumentResponse.JsonDeserialize<ResultIssueDocument>();
                }
                else
                {
                    logger.LogWarning("IssueDocument response is null.");
                    throw new MediatorException("IssueDocument response is null.", 0);
                }

                dispatcherMessage.EndPointResponse = ResultModel.Create(issueDocModel);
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
