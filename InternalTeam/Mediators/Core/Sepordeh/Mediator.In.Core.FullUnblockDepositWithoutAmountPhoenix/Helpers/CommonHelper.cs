using Mediator.In.Core.FullUnblockDepositWithoutAmountPhoenix.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.In.Core.FullUnblockDepositWithoutAmountPhoenix.Helpers
{
    public class CommonHelper
    {
        public static async Task<GetTranasctionModel> AddTransaction(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel)
        {
            var getTransactionModel = await dispatcherMessage.GetTransactionIdVer02(inputRequestModel.TransactionId);
            if (!getTransactionModel.IsSuccess)
            {
                throw new MediatorException("Check input TransactionId or BTS", getTransactionModel.RsCode);
            }

            var depositStateChangesTransactions = new DepositStateChangesTransaction
            {
                TransactionId = getTransactionModel.TransactionId,
                AccountNumber = inputRequestModel.Iban,
                Organization = inputRequestModel.OrganizationCode.ToSafeInt(),
                Password = inputRequestModel.LetterPassword,
                LetterNumber = inputRequestModel.LetterNumber,
                LetterCause = inputRequestModel.LetterCauseCode,
                WithdrawTraceNumber = inputRequestModel.WithdrawTraceNumber,
                DepositTraceNumber = inputRequestModel.DepositTraceNumber
            };
            dispatcherMessage.Transactions.Add(new Transaction<DepositStateChangesTransaction>(getTransactionModel.TransactionId, dispatcherMessage.ClientId, depositStateChangesTransactions, TransactionKind.FullUnblockDepositWithoutAmountPhoenix));
            return getTransactionModel;
        }

        public static void UpdateTransaction(DispatcherMessage dispatcherMessage, GeneralVO responseModel, Message message)
        {
            var transaction = dispatcherMessage.Transactions.Last();
            var depositStateChangesTransaction = (DepositStateChangesTransaction)transaction.TransactionObject;

            depositStateChangesTransaction.TransactionCode = responseModel.transactionCode;
            transaction.RsCode = message.RsCode;
            depositStateChangesTransaction.ErrorCode = responseModel.rsCode;
            depositStateChangesTransaction.Message = message.FaMessage;
            depositStateChangesTransaction.IsSuccess = message.RsCode == 1;
        }
    }
}