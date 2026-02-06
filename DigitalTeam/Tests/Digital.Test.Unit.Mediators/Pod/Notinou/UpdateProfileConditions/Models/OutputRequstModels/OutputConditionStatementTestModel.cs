using Digital.Test.Unit.Mediators.Pod.Notinou.UpdateProfileConditions.Models.InputRequestModels;
using Newtonsoft.Json;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.UpdateProfileConditions.Models.OutputRequstModels
{
    public class OutputConditionStatementTest
    {
        [JsonProperty("field", NullValueHandling = NullValueHandling.Ignore)]
        public string Field { get; set; }

        [JsonProperty("opp", NullValueHandling = NullValueHandling.Ignore)]
        public string Opp { get; set; }

        [JsonProperty("val", NullValueHandling = NullValueHandling.Ignore)]
        public string Val { get; set; }

        public static OutputConditionStatementTest Create(InputConditionStatementTest data)
        {
            if (data == null)
                return null;

            return new OutputConditionStatementTest
            {
                Field = data.Field,
                Opp = data.Opp,
                Val = data.Val
            };
        }
    }
}