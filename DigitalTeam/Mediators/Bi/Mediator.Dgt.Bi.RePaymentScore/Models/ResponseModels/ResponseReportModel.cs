using Newtonsoft.Json;

namespace Mediator.Dgt.Bi.RePaymentScore.Models.ResponseModels
{
    public class ResponseReport
    {
        [JsonProperty("SCORE")]
        public string Score { get; set; }

        [JsonProperty("errorCode")]
        public string ErrorCode { get; set; }

        [JsonProperty("errorMsg")]
        public string ErrorMsg { get; set; }

    }
}
