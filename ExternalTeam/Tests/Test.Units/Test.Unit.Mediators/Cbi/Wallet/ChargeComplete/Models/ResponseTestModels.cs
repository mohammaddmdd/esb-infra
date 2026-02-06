using Newtonsoft.Json;
using Test.Unit.Mediators.Cbi.Wallet.ChargeComplete.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Wallet.ChargeComplete.Models
{
    public class ResponseTest
    {
        [JsonProperty("message")]
        public MessageTest Message { get; set; }
    }
}
