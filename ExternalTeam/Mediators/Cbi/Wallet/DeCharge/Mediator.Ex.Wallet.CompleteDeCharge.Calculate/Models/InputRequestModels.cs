using Mediator.Ex.Wallet.CompleteDeCharge.Calculate.Models.SubModels;

namespace Mediator.Ex.Wallet.CompleteDeCharge.Calculate.Models
{
    public class InputRequest
    {
        public string RequestNo { get; set; }
        
        public string HostKey { get; set; }
    }

    public class PrepareDechargeInputRequest
    {
        public bool IsSuccess { get; set; }

        public ResultData ResultData { get; set; }
    }

    public class RegisterDechargeInputRequest
    {
        public bool IsSuccess { get; set; }
    }
}
