using System;
using System.Net;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Mediator.Ex.Chakad.NotifyCalculator.Shared;
using Mediator.Ex.Chakad.NotifyCalculator.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Chakad.NotifyCalculator.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;

namespace Mediator.Ex.Chakad.NotifyCalculator
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                logger.LogInformation($"ChequeIssueInputRequest IS :----> {dispatcherMessage.GetExtraValue<string>("ChequeIssueInputRequest")}");
                
                var chequeIssueInput = dispatcherMessage.GetExtraValue<string>("ChequeIssueInputRequest")?.JsonDeserialize<ChequeIssueInput>();

                logger.LogInformation($"PERSISTELECCHEQUE IS :----> {dispatcherMessage.GetExtraValue<string>($"RESPONSE-MEDIATOR.IN.CORE.PERSISTELECCHEQUE")}");
                var persistElecChequeInputRequest = dispatcherMessage.GetExtraValue<string>($"RESPONSE-MEDIATOR.IN.CORE.PERSISTELECCHEQUE")?.JsonDeserialize<InputRequest>();
                                
                if (chequeIssueInput?.Cheque?.NotifKind == NotifKind.PodRegister)
                {
                    if (persistElecChequeInputRequest.IsSuccess)
                    {
                        var chequeNotifyOutputRequest = OutputRequest.Create(chequeIssueInput?.Cheque?.AccountOwners?.FirstOrDefault().IdCode, chequeIssueInput?.Cheque?.SayadId);
                        dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.IN.MODERNBANKING.SIGNATURECHEQUENOTIFY", chequeNotifyOutputRequest.ToSafeJson());
                        dispatcherMessage.IsPreMediationStep = true;
                    }
                    else
                    {
                        var persistElecCheque = dispatcherMessage.GetExtraValue<string>($"REQUEST-MEDIATOR.IN.CORE.PERSISTELECCHEQUE");
                        CreateNotification(dispatcherMessage, persistElecCheque);
                        dispatcherMessage.FlowState = false;
                    }
                }
                else if (chequeIssueInput?.Cheque?.NotifKind == NotifKind.CGW)
                {
                    
                    if (persistElecChequeInputRequest is null || persistElecChequeInputRequest.IsSuccess)
                    {
                        var chequeIssueReponse = dispatcherMessage.GetExtraValue<string>($"RESPONSE-MEDIATOR.EX.CHAKAD.CHEQUEISSUE")?.JsonDeserialize<ChequeIssueResponse>();
                        var chakadCode = dispatcherMessage.GetExtraValue<string>($"Ex-Chakad-ErrorCode");
                        var chequeNotifyOutputRequest = OutputRequestForCgw.Create(chequeIssueInput?.Cheque?.AccountOwners?.FirstOrDefault().IdCode, chequeIssueInput?.Cheque?.SayadId, chakadCode, chequeIssueReponse);
                        dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.IN.MODERNBANKING.SIGNATURECHEQUENOTIFYFORASSURANCE", chequeNotifyOutputRequest.ToSafeJson());
                        dispatcherMessage.IsPreMediationStep = true;
                    }
                    else
                    {
                        var persistElecCheque = dispatcherMessage.GetExtraValue<string>($"REQUEST-MEDIATOR.IN.CORE.PERSISTELECCHEQUE");
                        CreateNotification(dispatcherMessage, persistElecCheque);
                        dispatcherMessage.FlowState = false;
                    }

                }
                else
                {
                    if (persistElecChequeInputRequest.IsSuccess)
                        UpdateTransaction(dispatcherMessage);
                    else
                    {
                        var persistElecCheque = dispatcherMessage.GetExtraValue<string>($"REQUEST-MEDIATOR.IN.CORE.PERSISTELECCHEQUE");
                        CreateNotification(dispatcherMessage, persistElecCheque);
                    }

                    dispatcherMessage.FlowState = false;
                }

                dispatcherMessage.StatusCode = HttpStatusCode.OK;
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        #region Private Method

        private static void UpdateTransaction(DispatcherMessage dispatcherMessage)
        {
            var transaction = dispatcherMessage.Transactions.Last();
            transaction.State = 5;
        }

        private static void CreateNotification(DispatcherMessage dispatcherMessage, string inputRequest)
        {
            var mediatorIndex = dispatcherMessage.MediatorNamespaces.FindIndex(f => f.Equals("Mediator.In.Core.PersistElecCheque", StringComparison.OrdinalIgnoreCase));
            dispatcherMessage.EndPointModel.EndPointUri = dispatcherMessage.MediadtorEndPoints[mediatorIndex];

            var transactionObj = new NotifTransaction
            {
                Id = dispatcherMessage.TransactionId,
                Body = inputRequest,
                NotifKind = NotificationKind.ChakadChequeIssueWithCoreRegister,
                RetryCount = 0
            };

            dispatcherMessage.AllowUpdateTranactionState = false;

            var transaction = new Transaction<NotifTransaction>(dispatcherMessage.TransactionId, dispatcherMessage.ClientId, transactionObj, TransactionKind.Notification);
            dispatcherMessage.Transactions.Add(transaction);
        }

        #endregion
    }
}