using Newtonsoft.Json;

namespace Mediator.Ex.Wallet.RegisterDeCharge.Models.SubModels
{
    public class ResultResponse
    {
        [JsonProperty("errorDesc")]
        public string ErrorDesc { get; set; }

        [JsonProperty("errorCode")]
        public long? ErrorCode { get; set; }
    }
}
