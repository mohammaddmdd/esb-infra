using Mediator.In.Core.InstallmentRepayment.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.Core.InstallmentRepayment.Helpers
{
    public class CommonHelper
    {
        public static async Task<string> AddTransactionAsync(DispatcherMessage dispatcherMessage, InputRequestModel request)
        {
            var transactionModel = await dispatcherMessage.GetTransactionIdVer02();
            if (!transactionModel.IsSuccess)
                throw new MediatorException("Check BTS", transactionModel.RsCode);

            if (string.IsNullOrEmpty(request.TransactionId))
                request.TransactionId = transactionModel.TransactionId; 
            

            var transactionObj = new InstallmentPaymentTransaction
            {
                TransactionId = request.TransactionId,
                Amount = long.Parse(request.Amount),
                SourceAccount = request.DepositNumber,
                EffectiveDate = request.EffectiveDate,
                FileNumber = request.FileNumber,
                Type = request.Type,

            };
            var transaction = new Transaction<InstallmentPaymentTransaction>(request.TransactionId, dispatcherMessage.ClientId, transactionObj, TransactionKind.InstallmentRepayment);
            dispatcherMessage.Transactions.Add(transaction);
            return transactionModel.RequestTransactionId;
        }
        public static async Task CompeleteTransaction(DispatcherMessage dispatcherMessage, Message message, string coreRscode = null, string transactionCode = null)
        {
            var transaction = dispatcherMessage.Transactions.Last();
            var transObject = (InstallmentPaymentTransaction)transaction.TransactionObject;

            transObject.IsSuccess = message.RsCode == 1;
            transObject.TransactionCode = transactionCode;
            transObject.Message = message.FaMessage;
            transaction.RsCode = message.RsCode;
            transObject.ErrorCode = coreRscode;
        }
    }
}
