using Newtonsoft.Json;

namespace Mediator.Ex.Wallet.SecurityInfo.Models.SubModels
{
    public class MessageResponse
    {
        [JsonProperty("result")]
        public ResultResponse Result { get; set; }

        [JsonProperty("data")]
        public Data Data { get; set; }
    }
}
