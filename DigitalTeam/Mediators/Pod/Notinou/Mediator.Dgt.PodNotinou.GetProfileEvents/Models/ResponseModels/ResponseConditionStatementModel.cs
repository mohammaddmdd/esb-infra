using Newtonsoft.Json;
namespace Mediator.Dgt.PodNotinou.GetProfileEvents.Models.ResponseModels
{
    public class ResponseConditionStatement
    {
        [JsonProperty("field")]
        public string Field { get; set; }

        [JsonProperty("opp")]
        public string Opp { get; set; }

        [JsonProperty("val")]
        public string Val { get; set; }

        [JsonProperty("popp")]
        public string Popp { get; set; }

        [JsonProperty("pfield")]
        public string Pfield { get; set; }
    }
}
