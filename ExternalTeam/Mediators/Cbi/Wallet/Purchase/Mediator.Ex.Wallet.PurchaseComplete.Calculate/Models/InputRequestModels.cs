using Mediator.Ex.Wallet.PurchaseComplete.Calculate.Models.SubModels;

namespace Mediator.Ex.Wallet.PurchaseComplete.Calculate.Models
{
    public class InputRequest
    {
        public string HostKey { get; set; }
    }
   
    public class PurchaseRegisterInputRequest
    {
        public bool IsSuccess { get; set; }
    }

    public class PurchasePrepareInputRequest
    {
        public bool IsSuccess { get; set; }
        public PurchasePrepareResultData ResultData { get; set; }
    }
}
