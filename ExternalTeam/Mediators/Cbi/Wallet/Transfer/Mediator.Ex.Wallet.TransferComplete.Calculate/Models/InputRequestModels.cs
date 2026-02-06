using Mediator.Ex.Wallet.TransferComplete.Calculate.Models.SubModels;

namespace Mediator.Ex.Wallet.TransferComplete.Calculate.Models
{
    public class InputRequest
    {
        public string HostKey { get; set; }
    }
   
    public class TransferRegisterInputRequest
    {
        public bool IsSuccess { get; set; }
    }
    public class TransferPrepareInputRequest
    {
        public bool IsSuccess { get; set; }
        public TransferPrepareResultData ResultData { get; set; }
    }
}
