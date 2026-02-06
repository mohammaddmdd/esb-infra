using Mediator.Ex.Wallet.RegisterDeCharge.Calculate.Models.SubModels;

namespace Mediator.Ex.Wallet.RegisterDeCharge.Calculate.Models
{
    public class InputRequest
    {
        public string RequestNo { get; set; }   
        
        public string PersonalWalletAccountNo { get; set; }
        
        public string DepositeNo { get; set; }
       
        public long Amount { get; set; }

        public string Description { get; set; }        
        
        public string HostKey { get; set; }
    }

    public class PrepareDeChargeInputRequest
    {
        public bool IsSuccess { get; set; }
        public ResultData ResultData { get; set; }
    }
}
