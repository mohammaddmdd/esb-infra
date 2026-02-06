using Digital.Test.Unit.Mediators.Pod.Notinou.AddUserProfileBulk.Helpers;
using Digital.Test.Unit.Mediators.Pod.Notinou.AddUserProfileBulk.Models.InputRequestModels;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.AddUserProfileBulk.Models.OutputRequestModels
{
    public class OutputConditionsTest
    {
        [JsonProperty("actionStatement", NullValueHandling = NullValueHandling.Ignore)]
        public List<object> ActionStatement { get; set; }

        [JsonProperty("active", NullValueHandling = NullValueHandling.Ignore)]
        public bool? Active { get; set; }

        [JsonProperty("conditionId", NullValueHandling = NullValueHandling.Ignore)]
        public long ConditionId { get; set; }

        [JsonProperty("conditionStatement", NullValueHandling = NullValueHandling.Ignore)]
        public List<object> ConditionStatement { get; set; }

        [JsonProperty("timeRestriction", NullValueHandling = NullValueHandling.Ignore)]
        public OutputTimeRestrictionTest TimeRestriction { get; set; }

        public static OutputConditionsTest Create(InputConditionsTest data)
        {
            if (data == null)
                return null;

            return new OutputConditionsTest
            { 
                Active = data.Active,
                ConditionId = data.ConditionId,
                TimeRestriction = OutputTimeRestrictionTest.Create(data.TimeRestriction),
                ConditionStatement = CommonHelperTest.ConvertCamelConditionStatementToPascal(data.ConditionStatement),
                ActionStatement = CommonHelperTest.ConvertActionStatementPascalObjectToCamel(data.ActionStatement)
            };
        }
    }
}
