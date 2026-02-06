using Newtonsoft.Json;

namespace Mediator.Dgt.Cms.CreditCard.ChangeCardAccountState.Models
{
    internal class Response
    {
        [JsonProperty("serviceRsCode")]
        public string ServiceRsCode { get; set; }

        [JsonProperty("serviceRsCodeString")]
        public string ServiceRsCodeString { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }
}