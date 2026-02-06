using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;

namespace Mediator.Ex.Wallet.TransferComplete.Models.SubModels
{
    public class TransferWalletNotifTransaction : NotifTransaction
    {
        public static NotifTransaction Create(string transactionId, string inputRequest)
        {
            if (string.IsNullOrWhiteSpace(transactionId) || string.IsNullOrWhiteSpace(inputRequest))
                return null;

            return new NotifTransaction
            {
                Id = transactionId,
                Body = inputRequest,
                NotifKind = NotificationKind.TransferWallet,
                RetryCount = 0
            };
        }
    }
}
