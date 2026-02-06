using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Wallet.ChargeComplete.Models.SubModels
{
    public class ResponseResultSetTest
    {
        [JsonProperty("output")]
        public ResponseOutputTest Output { get; set; }
    }
}
