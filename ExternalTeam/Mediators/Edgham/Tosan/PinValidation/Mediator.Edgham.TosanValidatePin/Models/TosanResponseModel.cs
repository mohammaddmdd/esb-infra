using Newtonsoft.Json;

namespace Mediator.Edgham.TosanValidatePin.Models
{
    public class TosanResponse
    {
        [JsonProperty("responseCode")]
        public string ResponseCode { get; set; }
    }
}
