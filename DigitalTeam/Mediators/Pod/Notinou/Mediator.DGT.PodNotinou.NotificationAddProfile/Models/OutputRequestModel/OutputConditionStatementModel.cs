using Mediator.DGT.PodNotinou.NotificationAddProfile.Models.InputModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.DGT.PodNotinou.NotificationAddProfile.Models.OutputRequestModel
{
    public class OutputConditionStatement
    {
        [JsonProperty("field", NullValueHandling = NullValueHandling.Ignore)]
        public string Field { get; set; }

        [JsonProperty("opp", NullValueHandling = NullValueHandling.Ignore)]
        public string Opp { get; set; }

        [JsonProperty("val", NullValueHandling = NullValueHandling.Ignore)]
        public string Val { get; set; }

        internal static OutputConditionStatement Create(ConditionStatement data)
        {
            if (data == null)
                return null;

            return new OutputConditionStatement()
            {
                Field = data.Field.ToSafeString(),
                Opp = data.Opp.ToSafeString(),
                Val = data.Val.ToSafeString(),
            };
        }
    }
}
