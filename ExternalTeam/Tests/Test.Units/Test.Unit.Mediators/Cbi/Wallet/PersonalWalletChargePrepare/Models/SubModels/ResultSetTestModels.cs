using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Wallet.PersonalWalletChargePrepare.Models.SubModels
{
    public class ResultSetTest
    {
        [JsonProperty("output")]
        public ResponseOutputTest Output { get; set; }
    }
}
