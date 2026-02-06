using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Wallet.PersonalWalletChargePrepare.Models.SubModels
{
    public class ResponseOutputTest
    {
        [JsonProperty("requestNo")]
        public string RequestNo { get; set; }
    }
}
