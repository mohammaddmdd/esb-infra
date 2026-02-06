using Newtonsoft.Json;

namespace Mediator.Dgt.PodNotinou.GetEventsCondition.Models.ResponseModels
{
    public class ResponseConditionStatement
    {
        [JsonProperty("field")]
        public string Field { get; set; }

        [JsonProperty("opp")]
        public string Opp { get; set; }

        [JsonProperty("val")]
        public string Val { get; set; }

        [JsonProperty("pOpp")]
        public string POpp { get; set; }

        [JsonProperty("pField")]
        public string PField { get; set; }

        [JsonProperty("valueToCompare")]
        public string ValueToCompare { get; set; }
    }
}
