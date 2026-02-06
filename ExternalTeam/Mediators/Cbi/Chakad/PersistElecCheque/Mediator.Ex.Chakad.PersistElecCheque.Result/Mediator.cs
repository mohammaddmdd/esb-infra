using System;
using System.Net;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Mediator.Ex.Chakad.PersistElecCheque.Result.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Chakad.PersistElecCheque.Result.Shared;
using Mediator.Ex.Chakad.PersistElecCheque.Result.Helpers;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using Mediator.Ex.Chakad.PersistElecCheque.Result.Models.SubModels;

//ESBEX-2699
//ESBEX-2955
namespace Mediator.Ex.Chakad.PersistElecCheque.Result
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var persistElecChequeInputRequest = dispatcherMessage.GetExtraValue<string>($"RESPONSE-MEDIATOR.IN.CORE.PERSISTELECCHEQUE")?.JsonDeserialize<InputRequest>();
                logger.MediatorInFlowData($"persistElecChequeInputRequest:{persistElecChequeInputRequest?.ToSafeJson()}");

                var chequeNotifyInputRequest = dispatcherMessage.GetExtraValue<string>($"RESPONSE-MEDIATOR.IN.MODERNBANKING.SIGNATURECHEQUENOTIFY")?.JsonDeserialize<InputRequest>();
                logger.MediatorInFlowData($"chequeNotifyInputRequest:{chequeNotifyInputRequest?.ToSafeJson()}");

                var chequeNotifyAssuranceInputRequest = dispatcherMessage.GetExtraValue<string>($"RESPONSE-MEDIATOR.IN.MODERNBANKING.SIGNATURECHEQUENOTIFYFORASSURANCE")?.JsonDeserialize<InputRequest>();
                logger.MediatorInFlowData($"chequeNotifyAssuranceInputRequest:{chequeNotifyAssuranceInputRequest?.ToSafeJson()}");

                var useChequeNotify = CommonHelper.GetConfig(dispatcherMessage, "Ex-Chakad-UseChequeNotify").ToSafeBool();
                var notifKind = dispatcherMessage.GetExtraValue<int>("NotifKind");
                if (persistElecChequeInputRequest is null && notifKind == (int)NotifKind.CGW)
                {
                    if (chequeNotifyAssuranceInputRequest?.IsSuccess != null && !chequeNotifyAssuranceInputRequest.IsSuccess)
                    {
                        var chequeIssueInput = dispatcherMessage.GetExtraValue<string>("ChequeIssueInputRequest")?.JsonDeserialize<ChequeIssueInput>();

                        var chequeIssueReponse = dispatcherMessage.GetExtraValue<string>($"RESPONSE-MEDIATOR.EX.CHAKAD.CHEQUEISSUE")?.JsonDeserialize<ChequeIssueResponse>();

                        var cgwNotifyInput = CgwNotifyInputRequest.Create(chequeIssueInput?.Cheque?.AccountOwners?.FirstOrDefault().IdCode, chequeIssueInput?.Cheque?.SayadId, chequeIssueReponse);
                        FillRequestHeaders(dispatcherMessage, cgwNotifyInput);
                        CreateCgwNotification(dispatcherMessage, cgwNotifyInput.ToSafeJson());

                        dispatcherMessage.EndPointResponse = Models.Result.Set(chequeIssueReponse).ToSafeJson();
                    }
                    else
                    {
                        logger.MediatorInFlowData("UpdateTransaction");
                        UpdateTransaction(dispatcherMessage);
                        dispatcherMessage.IsPreMediationStep = true;
                    }
                }
                else
                {
                    if (persistElecChequeInputRequest.IsSuccess && (!useChequeNotify || (chequeNotifyInputRequest?.IsSuccess != null && chequeNotifyInputRequest.IsSuccess)))
                    {

                        logger.MediatorInFlowData("UpdateTransaction");
                        UpdateTransaction(dispatcherMessage);
                    }
                    else if (persistElecChequeInputRequest.IsSuccess && (!useChequeNotify || (chequeNotifyAssuranceInputRequest?.IsSuccess != null && chequeNotifyAssuranceInputRequest.IsSuccess)))
                    {
                        logger.MediatorInFlowData("UpdateTransaction");
                        UpdateTransaction(dispatcherMessage);
                        dispatcherMessage.IsPreMediationStep = true;

                    }
                    else
                    {
                        var chequeIssueInput = dispatcherMessage.GetExtraValue<string>($"REQUEST-MEDIATOR.IN.CORE.PERSISTELECCHEQUE");
                        CreateNotification(dispatcherMessage, chequeIssueInput);
                    }
                }

                dispatcherMessage.IsPreMediationStep = true;
                dispatcherMessage.StatusCode = HttpStatusCode.OK;
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException me)
            {
                logger.MediatorInFlowCatch(me.Message, me);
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

        private static void CreateCgwNotification(DispatcherMessage dispatcherMessage, string inputRequest)
        {
            dispatcherMessage.EndPointModel.EndPointUri = CommonHelper.GetConfig(dispatcherMessage, "Ex-Chakad-ChequeIssueWithCgwUrl");
            var transactionObj = new NotifTransaction
            {
                Id = dispatcherMessage.TransactionId,
                Body = inputRequest,
                NotifKind = NotificationKind.ChakadChequeIssueCgw,
                RetryCount = 0
            };
            dispatcherMessage.AllowUpdateTranactionState = false;
            var transaction = new Transaction<NotifTransaction>(dispatcherMessage.TransactionId, dispatcherMessage.ClientId, transactionObj, TransactionKind.Notification);
            dispatcherMessage.Transactions.Add(transaction);
        }

        private static void FillRequestHeaders(DispatcherMessage dispatcherMessage, CgwNotifyInputRequest inputRequest)
        {
            inputRequest.RequestHeaders = new Dictionary<string, string>();
            var cgWHeaders = CommonHelper.GetConfig(dispatcherMessage, "ChequeIssueWithCgwRegisterHeaders").SplitString(",").ToList();
            foreach (var item in cgWHeaders)
            {
                var header = dispatcherMessage.RequestHeaders.Where(x => x.Key == item).FirstOrDefault();
                if (header.Key != null)
                    inputRequest.RequestHeaders.Add(header.Key, header.Value.FirstOrDefault());
            }
        }
        #endregion
    }
}