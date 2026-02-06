using Mediator.Ex.Wallet.Inquiry.Shares;
using ServiceBus.ApiGateway.Core.Business.Enums;


namespace Mediator.Ex.Wallet.Inquiry.Extensions
{
    public static class CommonExtension
    {
        public static int ToWalletType(this int TransactionType)
        {
            int walletType = TransactionType switch
            {
                (int)TransactionKind.PurchaseWallet => (int)WalletType.Purchase,
                (int)TransactionKind.TransferWallet => (int)WalletType.Transfer,
                (int)TransactionKind.DechargeWallet => (int)WalletType.Decharge,
                _ => (int)WalletType.All,
            };

            return walletType;
        }
        public static TransactionKind? ToTransactionKind(this int walletType)
        {
            TransactionKind? transactionKind = walletType switch
            {
                (int)WalletType.Purchase => TransactionKind.PurchaseWallet,
                (int)WalletType.Transfer => TransactionKind.TransferWallet,
                (int)WalletType.Decharge => TransactionKind.DechargeWallet,
                _ => null
            };
            return transactionKind;
        }
    }
}
