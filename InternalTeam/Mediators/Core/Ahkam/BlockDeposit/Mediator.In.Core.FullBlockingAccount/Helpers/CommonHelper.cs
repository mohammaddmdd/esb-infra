using Mediator.In.Core.FullBlockingAccount.Models;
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

namespace Mediator.In.Core.FullBlockingAccount.Helpers
{
    internal class CommonHelper
    {
        public static async Task<GetTranasctionModel> GetRequestTransactionId(DispatcherMessage dispatcherMessage, InputRequestModel requestItem)
        {
            var getTran = await dispatcherMessage.GetTransactionIdVer02(requestItem.TransactionId);
            if (!getTran.IsSuccess)
                throw new MediatorException("Check input TrxId or BTS", getTran.RsCode);

            return getTran;
        }
        public static async Task AddTransaction(DispatcherMessage dispatcherMessage, InputRequestModel requestItem,string transactionId)
        {
            var transactionObj = new DepositStateChangesTransaction
            {
                TransactionId = transactionId,
                AccountNumber = requestItem.Iban,
                BlockLetterNumber = requestItem.LetterNumber,
                LetterCause = requestItem.ReasonBlockingAccount,
                DueDate = requestItem.DueDate,
                BlockAmount = 0,
                BlockedAmount = 0,
                Organization = requestItem.Organization ?? 0,
                PersonType = requestItem.PersonType ?? 0,
                Port = requestItem.BlockPort.ToString(),
                PersonCode = requestItem.PersonCode
            };
            var transaction = new Transaction<DepositStateChangesTransaction>(transactionId, dispatcherMessage.ClientId, transactionObj, TransactionKind.FullBlockingAccount);
            dispatcherMessage.Transactions.Add(transaction);
        }
        public static async Task CompeleteTransaction(DispatcherMessage dispatcherMessage, Message message, string coreRscode, ResponseModel response = null)
        {
            var transaction = dispatcherMessage.Transactions.Last();
            var transObject = (DepositStateChangesTransaction)transaction.TransactionObject;

            transObject.IsSuccess = message.RsCode == 1;
            transObject.BlockOrUnBlockLetterId = response?.TraceNumber;
            transObject.TransactionCode = response?.TransactionCode;
            transObject.Message = message.FaMessage;
            transaction.RsCode = message.RsCode;
            transObject.ErrorCode = coreRscode;
        }
    }
}
