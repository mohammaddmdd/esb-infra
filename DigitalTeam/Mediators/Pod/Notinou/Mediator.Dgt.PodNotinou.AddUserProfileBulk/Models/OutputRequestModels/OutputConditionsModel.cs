using Mediator.Dgt.PodNotinou.AddUserProfileBulk.Helpers;
using Mediator.Dgt.PodNotinou.AddUserProfileBulk.Models.InputRequestModels;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.AddUserProfileBulk.Models.OutputRequestModels
{
    public class OutputConditions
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
        public OutputTimeRestriction TimeRestriction { get; set; }

        public static OutputConditions Create(InputConditions data, ILogger logger)
        {
            if (data == null)
                return null;

            return new OutputConditions
            { 
                Active = data.Active,
                ConditionId = data.ConditionId,
                TimeRestriction = OutputTimeRestriction.Create(data.TimeRestriction),
                ConditionStatement = CommonHelper.ConvertCamelConditionStatementToPascal(data.ConditionStatement, logger),
                ActionStatement = CommonHelper.ConvertActionStatementPascalObjectToCamel(data.ActionStatement, logger)
            };
        }
    }
}
