using Mediator.Dgt.PodNotinou.UpdateProfileConditions.Models.InputRequestModels;
using Newtonsoft.Json;

namespace Mediator.Dgt.PodNotinou.UpdateProfileConditions.Models.OutputRequstModels
{
    internal class OutputConditionStatement
    {
        [JsonProperty("field", NullValueHandling = NullValueHandling.Ignore)]
        public string Field { get; set; }

        [JsonProperty("opp", NullValueHandling = NullValueHandling.Ignore)]
        public string Opp { get; set; }

        [JsonProperty("val", NullValueHandling = NullValueHandling.Ignore)]
        public string Val { get; set; }

        public static OutputConditionStatement Create(InputConditionStatement data)
        {
            if (data == null)
                return null;

            return new OutputConditionStatement
            {
                Field = data.Field,
                Opp = data.Opp,
                Val = data.Val
            };
        }
    }
}