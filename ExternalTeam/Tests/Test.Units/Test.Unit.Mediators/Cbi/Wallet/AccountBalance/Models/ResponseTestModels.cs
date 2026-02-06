using Newtonsoft.Json;
using Test.Unit.Mediators.Cbi.Wallet.AccountBalance.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Wallet.AccountBalance.Models
{
    public class ResponseTest
    {
        [JsonProperty("message")]
        public MessageTest Message { get; set; }
    }
}
