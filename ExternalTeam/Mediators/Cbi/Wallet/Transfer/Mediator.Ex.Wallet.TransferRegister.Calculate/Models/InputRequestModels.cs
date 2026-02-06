using Mediator.Ex.Wallet.TransferRegister.Calculate.Models.SubModels;

namespace Mediator.Ex.Wallet.TransferRegister.Calculate.Models
{
    public class InputRequest
    {
        public string HostKey { get; set; }
        public string SourceWalletAccountNo { get; set; }
        public string TargetWalletAccountNo { get; set; }
        public long Amount { get; set; }
    }
    public class TransferPrepareInputRequest
    {
        public bool IsSuccess { get; set; }
        public ResultData ResultData { get; set; }
    }
}
