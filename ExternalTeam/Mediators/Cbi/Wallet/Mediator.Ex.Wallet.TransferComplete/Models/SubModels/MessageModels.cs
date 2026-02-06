using Newtonsoft.Json;


namespace Mediator.Ex.Wallet.TransferComplete.Models.SubModels
{
    public class Message
    {
        [JsonProperty("result")]
        public ResultResponse Result { get; set; }

        [JsonProperty("data")]
        public Data Data { get; set; }
    }
}
