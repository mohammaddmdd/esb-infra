using Newtonsoft.Json;

namespace Mediator.Ex.Hoda.StartAuth.Models
{
    public class HodaResponse
    {
        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("payload")]
        public Payload Payload { get; set; }

        [JsonProperty("error")]
        public string Error { get; set; }
    }

    public class Payload
    {
        [JsonProperty("refID")]
        public string RefID { get; set; }

        [JsonProperty("spReqId")]
        public string SpReqId { get; set; }
    }
}
