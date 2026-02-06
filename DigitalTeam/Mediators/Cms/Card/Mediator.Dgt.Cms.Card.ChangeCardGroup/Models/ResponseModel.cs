using Newtonsoft.Json;

namespace Mediator.Dgt.Cms.Card.ChangeCardGroup.Models
{
    public class Response
    {
        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("serviceRsCode")]
        public string ServiceRsCode { get; set; }

        [JsonProperty("serviceRsCodeString")]
        public string ServiceRsCodeString { get; set; }
    }
}