using Mediator.Dgt.Pod.CorePlatform.CashOutCheque.Result.Helpers;
using Mediator.Dgt.Pod.CorePlatform.CashOutCheque.Result.Models;
using Mediator.Dgt.Pod.CorePlatform.CashOutCheque.Result.Models.CashOutCheque;
using Mediator.Dgt.Pod.CorePlatform.CashOutCheque.Result.Models.IssueDocument;
using Mediator.Dgt.Pod.CorePlatform.CashOutCheque.Result.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Dgt.Pod.CorePlatform.CashOutCheque.Result
{
    /// <summary>
    /// ESBDGT-724, ESBDGT-778, ESBDGT-875, ESBDGT-923
    /// سرویس نقدشوندگی چک
    /// </summary>
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var extraValue = dispatcherMessage.GetExtraValue<string>($"{ConstVariables.PrefixResponse}-{ConstVariables.CashOutChequeMediator.ToUpper()}")?.ToSafeString();
                var cashOutChequeResult = extraValue.JsonDeserialize<ResultCashOutCheque>();

                var startIndex = dispatcherMessage.StaticValues[Settings.PodIbanPartStartIndex].ToSafeInt();
                var length = dispatcherMessage.StaticValues[Settings.PodIbanPartLength].ToSafeInt();
                var podIbanPart = dispatcherMessage.StaticValues[Settings.PodIbanPart];

                var isPod = inputRequest.DestinationIban.IsPod(startIndex, length, podIbanPart, logger);
                if (isPod)
                {
                    dispatcherMessage.EndPointResponse = extraValue;
                }
                else
                {
                    if (cashOutChequeResult.IsSuccess)
                    {
                        var sourceAccountNumber = isPod ? inputRequest.SourceIban : dispatcherMessage.ApiOptions[Settings.IntermediaryDeposit];
                        var sourceIssue = InputIssueItem.CreateSourceIssue(inputRequest, sourceAccountNumber);
                        var destinationIssue = InputIssueItem.CreateDestinationIssue(inputRequest);

                        var documentTitle = $"نقد شدن چک با تعهد پادی";

                        var issueInputModel = InputIssue.Create(inputRequest, documentTitle, sourceIssue, destinationIssue);
                        dispatcherMessage.SetExtraValue($"IssueModel", issueInputModel.ToSafeJson());

                        dispatcherMessage.IsPreMediationStep = true;
                    }
                    else
                    {
                        dispatcherMessage.EndPointResponse = extraValue;
                    }
                }

                logger.LogInformation($"!!! FlowState:{dispatcherMessage.FlowState}");
                logger.LogInformation($"*** ReverseActivation:{dispatcherMessage.ReverseActivation}");
                logger.LogInformation($"^^^ Irreversible:{dispatcherMessage.Irreversible}");
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }
    }
}