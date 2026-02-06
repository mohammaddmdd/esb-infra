using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Shahkar.ServiceIdMatchingEnc.Models.SubModels
{
    public class Data
    {
        [JsonProperty("result")]
        public string Result { get; set; }

        [JsonProperty("requestId")]
        public string RequestId { get; set; }

        [JsonProperty("response")]
        public long? Response { get; set; }

        [JsonProperty("comment")]
        public string Comment { get; set; }

        [JsonProperty("id")]
        public string Id { get; set; }
    }
}
