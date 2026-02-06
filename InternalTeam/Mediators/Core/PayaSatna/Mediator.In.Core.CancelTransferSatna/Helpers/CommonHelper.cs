using Mediator.In.Core.CancelTransferSatna.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.In.Core.CancelTransferSatna.Helpers
{
    public class CommonHelper
    { 
        public static async Task<GetTranasctionModel> AddTransaction(DispatcherMessage dispatcherMessage, InputRequestModel requestItem)
        {

            var getTransaction = await dispatcherMessage.GetTransactionIdVer02(requestItem.TransactionId);
            if (!getTransaction.IsSuccess)
                throw new MediatorException("Check input TrxId or BTS", getTransaction.RsCode);

            var transactionObj = new CancelTransferPayaTransaction
            {
                TransactionId = getTransaction.TransactionId,
            };
            var transaction = new Transaction<CancelTransferPayaTransaction>(getTransaction.TransactionId, dispatcherMessage.ClientId, transactionObj, TransactionKind.CancelTransferSatna);
            dispatcherMessage.Transactions.Add(transaction);
            return getTransaction;
        }
        public static async Task CompeleteTransaction(DispatcherMessage dispatcherMessage, Message message, string coreRscode)
       {
            var transaction = dispatcherMessage.Transactions.Last();
            var transObject = (CancelTransferPayaTransaction)transaction.TransactionObject;

            transObject.IsSuccess = message.RsCode == 1;
            transObject.Message = message.FaMessage;
            transaction.RsCode = message.RsCode;
            transObject.ErrorCode = coreRscode;
        }
    }
}
