using Mediator.In.Core.LoanSettlemenIb1.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.In.Core.LoanSettlemenIb1.Helpers
{
    public static class CommonHelper
    {
        public static async Task CheckTransactionId(DispatcherMessage dispatcherMessage, IRequestManager requestManager, InputRequestModel inputRequest)
        {
            var (success, rsCode) =
                   await requestManager.CheckTransactionIdFormat(inputRequest.TransactionId,
                       dispatcherMessage.Client);
            if (!success)
                throw new MediatorException("InvaidTransactionId", rsCode);
        }
        internal static void AddTranaction(DispatcherMessage dispatcherMessage, InputRequestModel requestItem, ILogger logger)
        {
            string accessToken = string.Empty;
            if (dispatcherMessage.RequestHeaders.ContainsKey("accessToken"))
            {
                accessToken = dispatcherMessage.RequestHeaders["accessToken"].First();
                logger.LogInformation(@$"Request sent with accessToken : {accessToken}");
            }
            var installmentPaymentDetail = new InstallmentPaymentTransaction
            {
                TransactionId = requestItem.TransactionId,
                Amount = Convert.ToInt64(requestItem.Amount),
                Type = requestItem.Type,
                FileNumber = requestItem.FileNumber,
                EffectiveDate = requestItem.EffectiveDate,
                Location = requestItem.Location,
                MetaData = string.IsNullOrEmpty(accessToken) ? null : new
                {
                    AccessToken = accessToken
                }.ToJson()
            };
            dispatcherMessage.Transactions.Add(new Transaction<InstallmentPaymentTransaction>(requestItem.TransactionId, dispatcherMessage.ClientId, installmentPaymentDetail, TransactionKind.LoanSettlementIb1));
        }
        public static void SetTransactionObject(bool isSuccess, string responseMessage, string rsCode, Message message, DispatcherMessage dispatcherMessage, string transactionCode = "")
        {
            var transaction = dispatcherMessage.Transactions.Last();
            var transactionObject = (InstallmentPaymentTransaction)transaction.TransactionObject;
            transactionObject.TransactionCode = (message.RsCode == 1) ? transactionCode : null;
            transactionObject.IsSuccess = isSuccess;
            transaction.RsCode = message.RsCode;
            transactionObject.Message = (string.IsNullOrEmpty(responseMessage)) ? message.FaMessage : responseMessage;
            transactionObject.ErrorCode = (message.RsCode == 1) ? null : rsCode;
        }
    }
}
