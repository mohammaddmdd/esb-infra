using Newtonsoft.Json;

namespace Mediator.Ex.Wallet.TransferRegister.Models
{
    public class OutputRequest
    {
        [JsonProperty("requestNo")]
        public string RequestNo { get; set; }

        [JsonProperty("sourceWalletAccountNo")]
        public string SourceWalletAccountNo { get; set; }

        [JsonProperty("targetWalletAccountNo")]
        public string TargetWalletAccountNo { get; set; }

        [JsonProperty("amount")]
        public long Amount { get; set; }

        internal static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null) return null;

            return new OutputRequest
            {
                Amount = inputRequest.Amount,
                RequestNo = inputRequest.RequestNo,
                SourceWalletAccountNo = inputRequest.SourceWalletAccountNo,
                TargetWalletAccountNo = inputRequest.TargetWalletAccountNo
            };
        }
    }
}
