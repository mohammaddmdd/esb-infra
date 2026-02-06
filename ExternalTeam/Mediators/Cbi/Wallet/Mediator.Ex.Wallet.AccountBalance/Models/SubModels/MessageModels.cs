
using Newtonsoft.Json;

namespace Mediator.Ex.Wallet.AccountBalance.Models.SubModels
{
    public class MessageResponse
    {
        [JsonProperty("result")]
        public ResultResponse Result { get; set; }

        [JsonProperty("data")]
        public DataResponse Data { get; set; }
    }
}
