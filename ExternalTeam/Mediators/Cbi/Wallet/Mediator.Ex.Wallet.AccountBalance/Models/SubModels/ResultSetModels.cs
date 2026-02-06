
using Newtonsoft.Json;

namespace Mediator.Ex.Wallet.AccountBalance.Models.SubModels
{
    public class ResultSet
    {
        [JsonProperty("output")]
        public OutputResponse Output { get; set; }
    }
}
