using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;

namespace Mediator.Ex.Wallet.TransferComplete.Models.SubModels
{
    public class WalletTransaction : TransactionObject
    {
        #region INPUT

        public string RequestNo { get; set; }

        public string HostKey { get; set; }

        public string WalletAccountNumber { get; set; }
        public string TargetWalletAccountNo { get; set; }

        public string Amount { get; set; }

        public int TransactionType { get; set; }

        #endregion

        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }

        public string ErrorCode { get; set; }

        public string Message { get; set; }

        public static WalletTransaction Create(InputRequest inputRequest, TransferInputRequest transferInputRequest = null)
        {
            if (inputRequest is null)
                return null;

            var transaction = new WalletTransaction()
            {
                RequestNo = inputRequest.RequestNo,
                HostKey = inputRequest.HostKey,
                WalletAccountNumber = transferInputRequest != null ? transferInputRequest.SourceWalletAccountNo.Trim() : inputRequest.SourceWalletAccountNo.Trim(),
                Amount = transferInputRequest != null ? transferInputRequest.Amount.ToString() : inputRequest.Amount.ToString(),
                TargetWalletAccountNo = transferInputRequest != null ? transferInputRequest.TargetWalletAccountNo.Trim() : inputRequest.TargetWalletAccountNo.Trim(),
                TransactionType = (int)TransactionKind.TransferWallet
            };

            return transaction;
        }
    }
}
