using Digital.Test.Unit.Mediators.Pod.Notinou.UpdateProfileConditions.Helpers;
using Digital.Test.Unit.Mediators.Pod.Notinou.UpdateProfileConditions.Models.InputRequestModels;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.UpdateProfileConditions.Models.OutputRequstModels
{
    public class OutputConditionTest
    {
        [JsonProperty("actionStatement", NullValueHandling = NullValueHandling.Ignore)]
        public List<object> ActionStatement { get; set; }

        [JsonProperty("conditionId", NullValueHandling = NullValueHandling.Ignore)]
        public long ConditionId { get; set; }

        [JsonProperty("active", NullValueHandling = NullValueHandling.Ignore)]
        public bool? Active { get; set; }

        [JsonProperty("conditionStatement", NullValueHandling = NullValueHandling.Ignore)]
        public List<object> ConditionStatement { get; set; }

        [JsonProperty("timeRestriction", NullValueHandling = NullValueHandling.Ignore)]
        public OutputTimeRestrictionTest TimeRestriction { get; set; }

        public static OutputConditionTest Create(InputConditionTest data, ILogger logger)
        {
            if (data == null)
                return null;

            return new OutputConditionTest
            {
                Active = data.Active,
                ActionStatement = CommonHelperTest.ConvertCamelActionStatementToPascal(data.ActionStatement, logger),
                ConditionId = data.ConditionId,
                ConditionStatement = CommonHelperTest.ConvertCamelConditionStatementToPascal(data.ConditionStatement, logger),
                TimeRestriction = OutputTimeRestrictionTest.Create(data.TimeRestriction)
            };
        }
    }
}