
namespace Mediator.Ex.Wallet.TransferRegister.Calculate.Models
{
    public class OutputRequest
    {
        public string HostKey { get; set; }
        public string RequestNo { get; set; }
        public string SourceWalletAccountNo { get; set; }
        public string TargetWalletAccountNo { get; set; }
        public long Amount { get; set; }

        public static OutputRequest Create(InputRequest inputRequest, string requestNo)
        {
            if (inputRequest is null || string.IsNullOrWhiteSpace(requestNo))
                return null;
            return new OutputRequest
            {
                HostKey = inputRequest.HostKey,
                RequestNo = requestNo,
                SourceWalletAccountNo = inputRequest.SourceWalletAccountNo,
                TargetWalletAccountNo = inputRequest.TargetWalletAccountNo,
                Amount = inputRequest.Amount
            };
        }
    }
}
