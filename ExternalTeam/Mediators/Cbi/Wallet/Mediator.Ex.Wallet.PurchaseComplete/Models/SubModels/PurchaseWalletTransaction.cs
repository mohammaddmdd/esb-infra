using ServiceBus.ApiGateway.Core.Business.TransactionModels;

namespace Mediator.Ex.Wallet.PurchaseComplete.Models.SubModels
{
    public class PurchaseWalletTransaction : TransactionObject
    {
        #region INPUT

        public string RequestNo { get; set; }

        public string HostKey { get; set; }

        public string WalletAccountNumber { get; set; }

        public string Amount { get; set; }

        public string Description { get; set; }

        #endregion

        public bool IsSuccess { get; set; }

        public string ErrorCode { get; set; }

        public string Message { get; set; }

        public static PurchaseWalletTransaction Create(InputRequest inputRequest, string personalWalletAccountNo = null, string amount = null, string description = null)
        {
            if (inputRequest is null)
                return null;

            var transaction = new PurchaseWalletTransaction()
            {
                RequestNo = inputRequest.RequestNo,
                HostKey = inputRequest.HostKey,
                WalletAccountNumber = personalWalletAccountNo ?? inputRequest.PersonalWalletAccountNo,
                Amount = amount ?? inputRequest.Amount,
                Description = description ?? inputRequest.Description
            };
            return transaction;
        }
    }
}
