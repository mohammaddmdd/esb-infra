using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Wallet.PersonalWalletChargePrepare.Models.SubModels
{
    public class ResponseResultTest
    {
        [JsonProperty("errorDesc")]
        public string ErrorDesc { get; set; }

        [JsonProperty("errorCode")]
        public int ErrorCode { get; set; }
    }
}
