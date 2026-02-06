using Newtonsoft.Json;

namespace Mediator.In.CCA.GetByCustomerParamter.Models
{
    public class ResponseModel
    {
        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("report")]
        public string Report { get; set; }
    }
}
