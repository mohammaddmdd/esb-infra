using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Wallet.ChargeRegister.Models.SubModels
{
    public class ResponseOutputTest
    {
        [JsonProperty("tryCount")]
        public int? TryCount { get; set; }
    }
}
