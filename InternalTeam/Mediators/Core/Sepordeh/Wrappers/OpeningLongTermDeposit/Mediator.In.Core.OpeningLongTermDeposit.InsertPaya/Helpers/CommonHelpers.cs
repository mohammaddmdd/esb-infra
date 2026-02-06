using Mediator.In.Core.OpeningLongTermDeposit.InsertPaya.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;

namespace Mediator.In.Core.OpeningLongTermDeposit.InsertPaya.Helpers
{
    public class CommonHelpers
    {
        internal static void UpdateTransaction(DispatcherMessage dispatcherMessage, PayaResponseModel responseModel)
        {
            var transaction = dispatcherMessage.Transactions.Last();
            var openingLongTermDepositTransaction = (OpeningLongTermDepositTransaction)transaction.TransactionObject;
            openingLongTermDepositTransaction.PayaTransactionId = dispatcherMessage.GetExtraValue<string>("PayaTransactionId");
        }
    }
}
