using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Wallet.ChargeRegister.Models.SubModels
{
    public class MessageTest
    {
        [JsonProperty("result")]
        public ResponseResultTest Result { get; set; }

        [JsonProperty("data")]
        public DataTest Data { get; set; }
    }
}
