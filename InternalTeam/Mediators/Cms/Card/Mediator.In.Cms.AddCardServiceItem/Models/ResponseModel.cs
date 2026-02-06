using Newtonsoft.Json;

namespace Mediator.In.Cms.AddCardServiceItem.Models
{
    public class ResponseModel
    {
        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("serviceRsCode")]
        public int ServiceRsCode { get; set; }

        [JsonProperty("serviceRsCodeString")]
        public string ServiceRsCodeString { get; set; }
        
    }
}
