using Newtonsoft.Json;

namespace Mediator.In.Core.InquiryClientInfoDbRequest.Models
{
    public class ResponseModel
    {
        [JsonProperty("Name")]
        public string Name { get; set; }
    }
}