using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.PodSpace.SearchDocument.Models
{
    public class InputInnerMetaQuery
    {
        [JsonProperty("field")]
        public string Field { get; set; }

        [JsonProperty("is", NullValueHandling = NullValueHandling.Ignore)]
        public string Is { get; set; }

        [JsonProperty("has", NullValueHandling = NullValueHandling.Ignore)]
        public string Has { get; set; }
    }
}