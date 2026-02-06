using Mediator.Dgt.PodNotinou.NotificationUpdateProfile.Models.InputRequestModels;
using Newtonsoft.Json;

namespace Mediator.Dgt.PodNotinou.NotificationUpdateProfile.Models.OutputRequstModels
{
    public class OutputRequestConditionStatement
    {
        [JsonProperty("field", NullValueHandling = NullValueHandling.Ignore)]
        public string Field { get; set; }

        [JsonProperty("opp", NullValueHandling = NullValueHandling.Ignore)]
        public string Opp { get; set; }

        [JsonProperty("val", NullValueHandling = NullValueHandling.Ignore)]
        public string Val { get; set; }

        internal static OutputRequestConditionStatement Set(InputConditionStatementModel data)
        {
            if (data == null)
                return null;

            return new OutputRequestConditionStatement
            {
                Field = data.Field,
                Opp = data.Opp,
                Val = data.Val
            };
        }
    }
}
