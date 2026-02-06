using Newtonsoft.Json;

namespace Mediator.Ex.Wallet.PrepareDeCharge.Models.SubModels
{
    public class ResponseResult
    {
        [JsonProperty("errorDesc")]
        public string ErrorDesc { get; set; }
        [JsonProperty("errorCode")]
        public int? ErrorCode { get; set; }
    }
}
