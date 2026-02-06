using Mediator.DGT.PodNotinou.NotificationAddProfile.Models.InputModels;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Logging;
using Mediator.Dgt.PodNotinou.NotificationAddProfile.Helper;

namespace Mediator.DGT.PodNotinou.NotificationAddProfile.Models.OutputRequestModel
{
    public class OutputCondition
    {
        [JsonProperty("actionStatements", NullValueHandling = NullValueHandling.Ignore)]
        public List<object> ActionStatements { get; set; }

        [JsonProperty("conditionId", NullValueHandling = NullValueHandling.Ignore)]
        public long ConditionId { get; set; }

        [JsonProperty("active", NullValueHandling = NullValueHandling.Ignore)]
        public bool Active { get; set; }

        [JsonProperty("conditionStatement", NullValueHandling = NullValueHandling.Ignore)]
        public List<object> ConditionStatement { get; set; }

        [JsonProperty("timeRestriction", NullValueHandling = NullValueHandling.Ignore)]
        public OutputTimeRestriction TimeRestriction { get; set; }

        public static List<OutputCondition> Create(List<InputCondition> data, ILogger logger)
        {
            if (data == null)
                return null;

            if (!data.Any())
                return new List<OutputCondition>();

            return data.Select(e => new OutputCondition()
            {
                ConditionId = e.ConditionId,
                Active = e.Active,
                TimeRestriction = OutputTimeRestriction.Create(e.TimeRestriction),
                ConditionStatement = CommonHelper.ConvertCamelConditionStatementToPascal(e.ConditionStatement, logger),
                ActionStatements = CommonHelper.ConvertActionStatementPascalObjectToCamel(e.ActionStatements, logger)
            }).ToList();
        }       
    }
}
