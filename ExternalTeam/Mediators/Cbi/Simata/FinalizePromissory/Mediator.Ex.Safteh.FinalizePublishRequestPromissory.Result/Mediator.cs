using Mediator.Ex.Safteh.FinalizePublishRequestPromissory.Result.Models;
using Mediator.Ex.Safteh.FinalizePublishRequestPromissory.Result.Models.SubModels;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.Ex.Safteh.FinalizePublishRequestPromissory.Result
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var saftehResultStr = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.EX.SAFTEH.FINALIZEPUBLISHREQUESTPROMISSORY");
                var saftehResult = saftehResultStr?.JsonDeserialize<SaftehResult>();
                var rsCodePairs = dispatcherMessage.ApiOptions["Ex-Promissory-RetryRsCodes"].SplitString(",").Select(r => r.SplitString(":")).ToList();
                var retryStatusCodePair = rsCodePairs?.FirstOrDefault(r => r.FirstOrDefault().ToSafeInt() == (int)dispatcherMessage.StatusCode);
                var hasAddTrxStatic = dispatcherMessage.StaticValues.TryGetValue("AddTrx", out var addTrx);

                if (retryStatusCodePair == null)
                {
                    if (hasAddTrxStatic && addTrx.ToSafeBool())
                    {
                        var hasIsInquiryStatic = dispatcherMessage.StaticValues.TryGetValue("IsInquiry", out var isInquiry);
                        if (saftehResult.RsCode == 1 && hasIsInquiryStatic && !isInquiry.ToSafeBool())
                            dispatcherMessage.AllowUpdateTranactionState = false;
                    }

                    if (!saftehResult.IsSuccess)
                    {
                        dispatcherMessage.EndPointResponse = saftehResultStr;
                        dispatcherMessage.FlowState = false;
                    }
                    else
                    {
                        var trxResult = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<TransactionModel>();
                        var verifySatnaRequest = OutputRequest.Set(trxResult);
                        dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.VERIFYSATNA", verifySatnaRequest.ToJson());
                        dispatcherMessage.IsPreMediationStep = true;
                    }                  
                }
                else
                {
                    if (hasAddTrxStatic && addTrx.ToSafeBool())
                    {
                        var hasIsInquiryStatic = dispatcherMessage.StaticValues.TryGetValue("IsInquiry", out var isInquiry);
                        dispatcherMessage.ReverseActivation = false;
                        dispatcherMessage.AllowUpdateTranactionState = false;

                        if (hasIsInquiryStatic && !isInquiry.ToSafeBool())
                            AddNotification(dispatcherMessage);
                    }

                    dispatcherMessage.EndPointResponse = saftehResultStr;
                    dispatcherMessage.FlowState = false;
                }

                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException ex)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        #region PrivateMethods       

        private void AddNotification(DispatcherMessage dispatcherMessage)
        {
            var saftehRequest = dispatcherMessage.GetExtraValue<string>("REQUEST-MEDIATOR.EX.SAFTEH.FINALIZEPUBLISHREQUESTPROMISSORY");
            var transactionId = dispatcherMessage.GetExtraValue<string>("SaftehTransactionId");

            var notifObj = new NotifTransaction
            {
                Id = transactionId,
                Body = saftehRequest,
                NotifKind = NotificationKind.FinalizePromissory,
                RetryCount = dispatcherMessage.ApiOptions["Ex-FinalizePublishRequestPromissory-RetryCount"].ToSafeInt()
            };

            var notif = new Transaction<NotifTransaction>(transactionId, dispatcherMessage.ClientId, notifObj, TransactionKind.Notification);
            dispatcherMessage.Transactions.Add(notif);
        }

        #endregion
    }
}