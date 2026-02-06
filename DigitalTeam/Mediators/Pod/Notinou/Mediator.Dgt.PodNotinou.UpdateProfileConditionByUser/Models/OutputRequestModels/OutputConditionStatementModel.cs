using Newtonsoft.Json;

namespace Mediator.Dgt.PodNotinou.UpdateProfileConditionByUser.Models.OutputRequestModels
{
    internal class OutputConditionStatement
    {
        [JsonProperty("field", NullValueHandling = NullValueHandling.Ignore)]
        public string Field { get; set; }

        [JsonProperty("opp", NullValueHandling = NullValueHandling.Ignore)]
        public string Opp { get; set; }

        [JsonProperty("val", NullValueHandling = NullValueHandling.Ignore)]
        public string Val { get; set; }
    }
}
