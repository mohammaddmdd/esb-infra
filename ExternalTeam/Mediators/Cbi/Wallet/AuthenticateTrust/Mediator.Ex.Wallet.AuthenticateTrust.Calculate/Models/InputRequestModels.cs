using Mediator.Ex.Wallet.AuthenticateTrust.Calculate.Models.SubModels;

namespace Mediator.Ex.Wallet.AuthenticateTrust.Calculate.Models
{
    public class InputRequest
    {
        public string HostKey { get; set; }
        public string NationalCode { get; set; }
    }

    public class CoreInputRequest
    {
        public ResultData ResultData { get; set; }
        public bool IsSuccess { get; set; }
    }
}
