using Mediator.Dgt.Pod.CorePlatform.Proxy.ChequesReceipt.Extensions;
using Mediator.Dgt.Pod.CorePlatform.Proxy.ChequesReceipt.Models;
using Mediator.Dgt.Pod.CorePlatform.Proxy.ChequesReceipt.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;



namespace Mediator.Dgt.Pod.CorePlatform.Proxy.ChequesReceipt
{
    /// <summary>
    /// ESBDGT-805, ESBDGT-942
    ///  سرویس جنرال بابت صدور سند وصول چک
    /// </summary>
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                logger.LogInformation($"StepIndex {dispatcherMessage.MediatorIndex} - MediateInFlow");

                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                string transactionType = await CheckTransactionType(inputRequest.SourceIban, inputRequest.DestinationIban, dispatcherMessage, logger);

                dispatcherMessage.BodyBytes = OutputRequest.Create(inputRequest).ToSafeJson().ConvertToBytes();

                switch (transactionType)
                {
                    case ConstVariables.IssueDocTransactionType:
                        {
                            logger.LogInformation($"IssueDoc:Traditional->Traditional");
                            logger.LogInformation($"Transaction Type is IssueDoc and will go to Mediator:{ConstVariables.IssueDocMediator} to start");
                            dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf(ConstVariables.IssueDocMediator);
                            break;
                        }
                    case ConstVariables.CashInTransactionType:
                        {
                            logger.LogInformation($"CashIn:Traditional -> Digital");
                            logger.LogInformation($"Transaction Type is CashIn and will go to Mediator:{ConstVariables.CashInMediator} to start");
                            dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf(ConstVariables.CashInMediator);
                            break;
                        }
                    case ConstVariables.CashOutTransactionType:
                        {
                            logger.LogInformation($"CashOut:Digital->Traditional / Digital->Digital");
                            logger.LogInformation($"Transaction Type is Cashout and will go to Mediator:{ConstVariables.CashOutMediator} to start");
                            dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf(ConstVariables.CashOutMediator);
                            break;
                        }
                    default:
                        {
                            logger.MediatorInFlowCatch($"transactionType Is Not Valid");
                            throw new MediatorException("TransactionType Is Not Valid", (int)RsCodeTypes.UnvalidSheba);
                        }
                }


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


        private async Task<string> CheckTransactionType(string SourceIban, string DestinationIban, DispatcherMessage dispatcherMessage, ILogger logger)
        {
            var startIndex = dispatcherMessage.StaticValues[Settings.PodIbanPartStartIndex].ToSafeInt();
            var length = dispatcherMessage.StaticValues[Settings.PodIbanPartLength].ToSafeInt();
            var podIbanPart = dispatcherMessage.StaticValues[Settings.PodIbanPattern].ToSafeString();

            var SourceIsPod = SourceIban.IsPod(startIndex, length, podIbanPart, logger);
            var destinationIsPod = DestinationIban.IsPod(startIndex, length, podIbanPart, logger);
            //CashOut : Digital->Traditional / Digital->Digital
            //CashIn : Traditional -> Digital
            //IssueDoc :Traditional -> Traditional
            string transactionType = string.Empty;

            if (!SourceIsPod.HasValue || !destinationIsPod.HasValue)
                transactionType = null;
            else if (SourceIsPod.GetValueOrDefault(false))
                transactionType = ConstVariables.CashOutTransactionType;
            else if (destinationIsPod.GetValueOrDefault(false))
                transactionType = ConstVariables.CashInTransactionType;
            else if (!destinationIsPod.GetValueOrDefault(false) && !SourceIsPod.GetValueOrDefault(false))
                transactionType = ConstVariables.IssueDocTransactionType;
            else
                transactionType = null;


                return transactionType;

        }
    }
}
