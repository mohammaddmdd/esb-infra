using Newtonsoft.Json;

namespace Mediator.In.Core.SaveRequest.Models
{
    public class TransferMoneyNewRequestInputRequestModel : InputRequestModel
    {
        [JsonProperty("debtorDeposit")]
        public string DebtorDeposit { get; set; }

        [JsonProperty("creditorDeposit")]
        public string CreditorDeposit { get; set; }

        [JsonProperty("swiftCode")]
        public string SwiftCode { get; set; }

        [JsonProperty("amount")]
        public string Amount { get; set; }

        [JsonProperty("documentExtraInfo")]
        public string DocumentExtraInfo { get; set; }

        [JsonProperty("signatureImage")]
        public string SignatureImage { get; set; }
    }
}
