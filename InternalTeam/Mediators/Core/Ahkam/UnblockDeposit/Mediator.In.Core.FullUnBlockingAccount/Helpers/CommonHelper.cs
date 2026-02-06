using Mediator.In.Core.FullUnBlockingAccount.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.In.Core.FullUnBlockingAccount.Helpers
{
    public class CommonHelper
    {

        public static async Task<GetTranasctionModel> GetRequestTransactionId(DispatcherMessage dispatcherMessage, InputRequestModel requestItem)
        {
            var getTran = await dispatcherMessage.GetTransactionIdVer02(requestItem.TransactionId);
            if (!getTran.IsSuccess)
                throw new MediatorException("Check input TrxId or BTS", getTran.RsCode);

            return getTran;
        }
        public static async Task AddTransactionAsync(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel, string TransactionId)
        {
            var transactionObj = new DepositStateChangesTransaction
            {
                TransactionId = TransactionId,
                LetterNumber = inputRequestModel.LetterNumber,
                AccountNumber = inputRequestModel.Iban,
                BlockLetterNumber = inputRequestModel.BlockLetterNumber,
                LetterCause = inputRequestModel.ReasonBlockingAccount,
                BlockOrUnBlockLetterId = inputRequestModel.TraceNumber,
                BlockAmount = 0,
                BlockedAmount = 0,
                Organization = inputRequestModel.Organization ?? 0,
                PersonType = inputRequestModel.PersonType ?? 0,
                PersonCode = inputRequestModel.PersonCode,
                Port = inputRequestModel.UnblockPort.ToString()
            };
            var transaction = new Transaction<DepositStateChangesTransaction>(TransactionId, dispatcherMessage.ClientId, transactionObj, TransactionKind.FullUnBlockingAccount);
            dispatcherMessage.Transactions.Add(transaction);
        }

        public static void UpdateTransaction(IDispatcherMessage dispatcherMessage, Message message, ResponseModel model = null)
        {
            var transaction = dispatcherMessage.Transactions.Last();
            var transactionObject = (DepositStateChangesTransaction)transaction.TransactionObject;
            transaction.RsCode = message.RsCode;
            transactionObject.IsSuccess = message.RsCode == 1;
            transactionObject.ErrorCode = model?.RsCode;
            transactionObject.Message = message.FaMessage;
            transactionObject.TransactionCode = model?.TransactionCode;
        }


    }
}
