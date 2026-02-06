using Newtonsoft.Json;

namespace Mediator.Ex.Wallet.ChargeRegister.Models.SubModels
{
    public class ResultSet
    {
        [JsonProperty("output")]
        public ResponseOutput Output { get; set; }
    }
}
