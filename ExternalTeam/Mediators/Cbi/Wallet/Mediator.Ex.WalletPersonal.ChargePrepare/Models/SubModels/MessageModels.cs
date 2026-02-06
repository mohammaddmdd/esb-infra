using Newtonsoft.Json;

namespace Mediator.Ex.WalletPersonal.ChargePrepare.Models.SubModels
{
    public class Message
    {
        [JsonProperty("result")]
        public ResponseResult Result { get; set; }

        [JsonProperty("data")]
        public Data Data { get; set; }
    }
}
