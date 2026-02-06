using Newtonsoft.Json;

namespace Mediator.Dgt.PodNotinou.UpdateProfileConditionByUser.Models.OutputRequestModels
{
    internal class OutputActionStatement
    {
        [JsonProperty("action", NullValueHandling = NullValueHandling.Ignore)]
        public string Action { get; set; }

        [JsonProperty("name", NullValueHandling = NullValueHandling.Ignore)]
        public string Name { get; set; }

        [JsonProperty("type", NullValueHandling = NullValueHandling.Ignore)]
        public string Type { get; set; }
    }
}
