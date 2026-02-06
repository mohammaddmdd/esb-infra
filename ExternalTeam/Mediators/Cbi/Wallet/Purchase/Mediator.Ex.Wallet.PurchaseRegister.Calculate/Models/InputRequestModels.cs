using Mediator.Ex.Wallet.PurchaseRegister.Calculate.Models.SubModels;

namespace Mediator.Ex.Wallet.PurchaseRegister.Calculate.Models
{
    public class InputRequest
    {
        public string NationalCode { get; set; }
        public string HostKey { get; set; }
        public string PersonalWalletAccountNo { get; set; }
        public string CommercialWalletAccountNo { get; set; }
        public long Amount { get; set; }
        public int? TerminalID { get; set; }
        public string Description { get; set; }
    }
    public class PurchasePrepareInputRequest
    { 
        public bool IsSuccess { get; set; }
        public ResultData ResultData { get; set; }
    }
}
