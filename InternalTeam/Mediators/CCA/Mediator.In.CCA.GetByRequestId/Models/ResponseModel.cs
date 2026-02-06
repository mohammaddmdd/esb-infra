using Newtonsoft.Json;

namespace Mediator.In.CCA.GetByRequestId.Models
{
    public class ResponseModel
    {
        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("report")]
        public string Report { get; set; }
    }
}
