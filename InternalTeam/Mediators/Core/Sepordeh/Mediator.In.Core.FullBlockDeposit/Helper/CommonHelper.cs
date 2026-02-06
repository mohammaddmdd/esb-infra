using Mediator.In.Core.FullBlockDeposit.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
//using ServiceBus.ApiGateway.Core.Business.MessageStuff;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System.Linq;
using System.Threading.Tasks;


namespace Mediator.In.Core.FullBlockDeposit.Helpers
{
    internal class CommonHelper
    {
        internal static async Task<GetTranasctionModel> AddTransaction(DispatcherMessage dispatcherMessage, InputRequestModel request)
        {
            var getTransactionModel = await dispatcherMessage.GetTransactionIdVer02(request.TransactionId);
            if (!getTransactionModel.IsSuccess)
            {
                throw new MediatorException("Check input TransactionId or BTS", getTransactionModel.RsCode);
            }
            var depositStateChangesTransaction = new DepositStateChangesTransaction
            {
                TransactionId = request.TransactionId,
                AccountNumber = request.Iban,
                LetterCause = request.LetterCauseCode,
                Port = request?.BlockPort.ToString(),
                BlockLetterNumber = request.LetterNumber.ToSafeString(),
                DueDate = request.LetterDeadline,
                Organization = request.OrganizationCode.ToSafeInt(),
            };
            dispatcherMessage.Transactions.Add(new Transaction<DepositStateChangesTransaction>(getTransactionModel.TransactionId, dispatcherMessage.ClientId, depositStateChangesTransaction, TransactionKind.FullBlockDeposit));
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
            depositStateChangesTransaction.BlockOrUnBlockLetterId = responseModel.otherValues.GetValue("blockOrUnBlockLetterId");
        }
    }
}