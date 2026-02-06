using Newtonsoft.Json;

namespace Mediator.In.Cms.CloseCardAccount.Models
{
    public class ResponseModel
    {
        [JsonProperty("cardAccountStateType")]
        public string CardAccountStateType { get; set; }

        [JsonProperty("cardAccountStateTitle")]
        public string CardAccountStateTitle { get; set; }

        [JsonProperty("cardAccountNextState")]
        public string CardAccountNextState { get; set; }

        [JsonProperty("cardAccountNextStateTitle")]
        public string CardAccountNextStateTitle { get; set; }

        [JsonProperty("serviceRsCode")]
        public int ServiceRsCode { get; set; }

        [JsonProperty("serviceRsCodeString")]
        public string ServiceRsCodeString { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }
}
