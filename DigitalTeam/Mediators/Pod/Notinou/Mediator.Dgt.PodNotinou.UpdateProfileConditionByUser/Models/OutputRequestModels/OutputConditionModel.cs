using Mediator.Dgt.PodNotinou.UpdateProfileConditionByUser.Helpers;
using Mediator.Dgt.PodNotinou.UpdateProfileConditionByUser.Models.InputRequestModels;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.UpdateProfileConditionByUser.Models.OutputRequestModels
{
    internal class OutputCondition
    {
        [JsonProperty("actionStatement", NullValueHandling = NullValueHandling.Ignore)]
        public List<object> ActionStatement { get; set; }

        [JsonProperty("active", NullValueHandling = NullValueHandling.Ignore)]
        public bool? Active { get; set; }

        [JsonProperty("conditionStatement", NullValueHandling = NullValueHandling.Ignore)]
        public List<object> ConditionStatement { get; set; }

        [JsonProperty("timeRestriction", NullValueHandling = NullValueHandling.Ignore)]
        public OutputTimeRestriction TimeRestriction { get; set; }

        public static OutputCondition Create(InputCondition data, ILogger logger)
        {
            if (data == null)
                return null;

            return new OutputCondition
            {
                Active = data.Active,
                ActionStatement = CommonHelper.ConvertPascalActionStatementToCamel(data.ActionStatement, logger),
                ConditionStatement = CommonHelper.ConvertPascalConditionStatementToCamel(data.ConditionStatement, logger),
                TimeRestriction = OutputTimeRestriction.Create(data.TimeRestriction)
            };
        }
    }
}
