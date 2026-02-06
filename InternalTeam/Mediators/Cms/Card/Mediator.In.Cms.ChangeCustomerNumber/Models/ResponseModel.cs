using Newtonsoft.Json;

namespace Mediator.In.Cms.ChangeCustomerNumber.Models
{
    public class ResponseModel
    {
        [JsonProperty("serviceRsCode")]
        public int ServiceRsCode { get; set; }

        [JsonProperty("serviceRsCodeString")]
        public string ServiceRsCodeString { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }
}
