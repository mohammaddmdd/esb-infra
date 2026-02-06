using Newtonsoft.Json;

namespace Mediator.Ex.Wallet.CompleteDeCharge.Models.SubModels
{
    public class Message
    {
        [JsonProperty("result")]
        public ResponseResult Result { get; set; }
    }
}
