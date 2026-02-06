using Newtonsoft.Json;

namespace Mediator.Ex.Wallet.AccountStatement.Models.SubModels
{
    public class ResultSetResponse
    {
        [JsonProperty("output")]
        public OutputResponse Output { get; set; }
    }
}
