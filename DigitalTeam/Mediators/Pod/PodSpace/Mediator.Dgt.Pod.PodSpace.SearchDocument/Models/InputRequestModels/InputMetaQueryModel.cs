using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.PodSpace.SearchDocument.Models
{
    public class InputMetaQuery
    {
        [JsonProperty("field")]
        public string Field { get; set; }

        [JsonProperty("is", NullValueHandling = NullValueHandling.Ignore)]
        public string Is { get; set; }

        [JsonProperty("has", NullValueHandling = NullValueHandling.Ignore)]
        public string Has { get; set; }

        [JsonProperty("and", NullValueHandling = NullValueHandling.Ignore)]
        public List<InputInnerMetaQuery> And { get; set; }

        [JsonProperty("or", NullValueHandling = NullValueHandling.Ignore)]
        public List<InputInnerMetaQuery> Or { get; set; }
    }
}