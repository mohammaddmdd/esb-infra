using Newtonsoft.Json;
using Test.Unit.Mediators.Cbi.Wallet.ChargeRegister.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Wallet.ChargeRegister.Models
{
    public class ResponseTest
    {
        [JsonProperty("message")]
        public MessageTest Message { get; set; }
    }
}
