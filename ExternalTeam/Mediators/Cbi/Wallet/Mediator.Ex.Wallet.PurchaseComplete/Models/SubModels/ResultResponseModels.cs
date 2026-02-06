using Newtonsoft.Json;

namespace Mediator.Ex.Wallet.PurchaseComplete.Models.SubModels
{
    public class ResultResponse
    {
        [JsonProperty("errorDesc")]
        public string ErrorDesc { get; set; }
        [JsonProperty("errorCode")]
        public int? ErrorCode { get; set; }
    }
}
