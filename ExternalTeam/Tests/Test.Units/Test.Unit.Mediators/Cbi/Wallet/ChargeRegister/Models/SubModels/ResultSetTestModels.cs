using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Wallet.ChargeRegister.Models.SubModels
{
    public class ResultSetTest
    {
        [JsonProperty("output")]
        public ResponseOutputTest Output { get; set; }
    }
}
