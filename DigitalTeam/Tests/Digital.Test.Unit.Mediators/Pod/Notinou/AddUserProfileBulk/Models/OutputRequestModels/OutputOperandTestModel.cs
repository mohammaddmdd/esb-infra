using Newtonsoft.Json;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.AddUserProfileBulk.Models.OutputRequestModels
{
    public class OutputOperandTest
    {
        [JsonProperty("action", NullValueHandling = NullValueHandling.Ignore)]
        public string Action { get; set; }

        [JsonProperty("name", NullValueHandling = NullValueHandling.Ignore)]
        public string Name { get; set; }

        [JsonProperty("type", NullValueHandling = NullValueHandling.Ignore)]
        public string Type { get; set; }
    }
}

