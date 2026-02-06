using Mediator.In.Core.BlockDepositAmountPhoenix.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.MessageStuff;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.In.Core.BlockDepositAmountPhoenix.Helpers
{
    internal class CommonHelper
    {
        internal static async Task<GetTranasctionModel> AddTransaction(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel)
        {
            var getTransactionModel = await dispatcherMessage.GetTransactionIdVer02(inputRequestModel.TransactionId);
            if (!getTransactionModel.IsSuccess)
            {
                throw new MediatorException("Check input TransactionId or BTS", getTransactionModel.RsCode);
            }
            var depositStateChangesTransaction = new DepositStateChangesTransaction
            {
                TransactionId = getTransactionModel.TransactionId,
                AccountNumber = inputRequestModel.Iban,
                Organization = inputRequestModel.OrganizationCode.ToSafeInt(),
                Password = inputRequestModel.Password,
                LetterNumber = inputRequestModel.LetterNumber,
                LetterCause = inputRequestModel.LetterCauseCode,
                Port = inputRequestModel.Port,
                DueDate = inputRequestModel.DueDate,
                BlockAmount = inputRequestModel.BlockAmount.ToSafeLong()
            };
            dispatcherMessage.Transactions.Add(new ServiceBus.ApiGateway.Core.Business.TransactionModels.Transaction<DepositStateChangesTransaction>(getTransactionModel.TransactionId, dispatcherMessage.ClientId, depositStateChangesTransaction, TransactionKind.BlockDepositAmountPhoenix));
            return getTransactionModel;
        }

        internal static void UpdateTransaction(DispatcherMessage dispatcherMessage, GeneralVO responseModel, Message message)
        {
            var transaction = dispatcherMessage.Transactions.Last();
            var depositStateChangesTransaction = (DepositStateChangesTransaction)transaction.TransactionObject;

            depositStateChangesTransaction.TransactionCode = responseModel.transactionCode;
            transaction.RsCode = message.RsCode;
            depositStateChangesTransaction.ErrorCode = responseModel.rsCode;
            depositStateChangesTransaction.Message = message.FaMessage;
            depositStateChangesTransaction.IsSuccess = message.RsCode == 1;
            if (depositStateChangesTransaction.IsSuccess)
            {
                depositStateChangesTransaction.TraceNumber = responseModel.otherValues.GetValue("traceNumber");
            }
        }
    }
}
