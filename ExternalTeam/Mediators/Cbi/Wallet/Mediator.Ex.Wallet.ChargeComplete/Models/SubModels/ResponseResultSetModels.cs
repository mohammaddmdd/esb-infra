using Newtonsoft.Json;

namespace Mediator.Ex.Wallet.ChargeComplete.Models.SubModels
{
    public class ResponseResultSet
    {
        [JsonProperty("output")]
        public ResponseOutput Output { get; set; }
    }
}
