using Newtonsoft.Json;
using Test.Unit.Mediators.Cbi.Wallet.PersonalWalletChargePrepare.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Wallet.PersonalWalletChargePrepare.Models
{
    public class ResponseTest
    {
        [JsonProperty("message")]
        public MessageTest Message { get; set; }
    }
}
