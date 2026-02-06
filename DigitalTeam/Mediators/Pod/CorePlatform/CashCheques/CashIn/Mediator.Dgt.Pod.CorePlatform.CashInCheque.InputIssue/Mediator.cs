using Mediator.Dgt.Pod.CorePlatform.CashInCheque.InputIssue.Models;
using Mediator.Dgt.Pod.CorePlatform.CashInCheque.InputIssue.Models.IssueDocument;
using Mediator.Dgt.Pod.CorePlatform.CashInCheque.InputIssue.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Dgt.Pod.CorePlatform.CashInCheque.InputIssue
{
    /// <summary>
    /// ESBDGT-696, ESBDGT-924
    /// سرویس وصول چک با ذینفع سپرده دیجیتال
    /// </summary>
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var sourceIssue = IssueItemInput.CreateSourceIssue(inputRequest);
                var destinationIssue = IssueItemInput.CreateDestinationIssue(inputRequest, dispatcherMessage.ApiOptions[Settings.DestinationAccountNumber]);
                var documentTitle = $"وصول چک با ذینفع پادی {inputRequest.DestinationIban}";

                var issueInputModel = IssueInput.Create(inputRequest, documentTitle, sourceIssue, destinationIssue);
                dispatcherMessage.SetExtraValue($"IssueModel", issueInputModel.ToSafeJson());

                dispatcherMessage.IsPreMediationStep = true;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch($"Unhandled - {ex.Message}", ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }
    }
}