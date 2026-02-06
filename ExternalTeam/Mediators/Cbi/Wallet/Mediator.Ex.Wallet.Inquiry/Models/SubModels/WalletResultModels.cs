using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Ex.Wallet.Inquiry.Extensions;
using Mediator.Ex.Wallet.Inquiry.Shares;

namespace Mediator.Ex.Wallet.Inquiry.Models.SubModels
{
    public class WalletResult
    {
        public int TransactionState { get; set; }
        public string TransactionId { get; set; }
        public string WalletAccountNumber { get; set; }
        public string TargetWalletAccountNo { get; set; }
        public int WalletType { get; set; }
        public string Amount { get; set; }
        public string TransactionDate { get; set; }
        public string RequestNo { get; set; }
        public string Description { get; set; }
        public string Message { get; set; }

        public static WalletResult Create(Response response)
        {
            if (response is null)
                return null;
            return new WalletResult
            {
                Amount = response.Amount,
                TransactionDate = new PersianDateTimeHelper(response.InsertDate).ToString(MediatorConst.DbDateFormat),
                Description = response.Description,
                Message = response.Message,
                RequestNo = response.RequestNo,
                TargetWalletAccountNo = response.TargetWalletAccountNo,
                TransactionId = response.TransactionId,
                TransactionState = response.TransactionState,
                WalletAccountNumber = response.WalletAccountNumber,
                WalletType = response.TransactionType.ToWalletType(),
            };
        }
    }
}
