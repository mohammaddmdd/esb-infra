using Newtonsoft.Json;

namespace Mediator.Ex.Wallet.PrepareDeCharge.Models.SubModels
{
    public class Message
    {
        [JsonProperty("result")]
        public ResponseResult Result { get; set; }

        [JsonProperty("data")]
        public Data Data { get; set; }
    }
}
