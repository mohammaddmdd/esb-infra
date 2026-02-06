using Mediator.Dgt.PodNotinou.NotificationUpdateProfile.Helpers;
using Mediator.Dgt.PodNotinou.NotificationUpdateProfile.Models.InputRequestModels;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.PodNotinou.NotificationUpdateProfile.Models.OutputRequstModels
{
    public class OutputRequestCondition
    {
        [JsonProperty("actionStatement", NullValueHandling = NullValueHandling.Ignore)]
        public List<object> ActionStatement { get; set; }

        [JsonProperty("active", NullValueHandling = NullValueHandling.Ignore)]
        public bool? Active { get; set; }

        [JsonProperty("conditionId")]
        public long ConditionId { get; set; }

        [JsonProperty("conditionStatement", NullValueHandling = NullValueHandling.Ignore)]
        public List<object> ConditionStatement { get; set; }

        [JsonProperty("timeRestriction", NullValueHandling = NullValueHandling.Ignore)]
        public OutputRequestTimeRestriction TimeRestriction { get; set; }

        internal static List<OutputRequestCondition> Set(List<InputCondition> data, ILogger logger)
        {
            if (data == null)
                return null;

            if (!data.Any())
                return new List<OutputRequestCondition>();

            return data.Select(e => new OutputRequestCondition
            {
                Active = e.Active,
                ActionStatement = CommonHelper.ConvertCamelActionStatementToPascal(e.ActionStatement, logger),
                ConditionId = e.ConditionId,
                ConditionStatement = CommonHelper.ConvertCamelConditionStatementToPascal(e.ConditionStatement, logger),
                TimeRestriction = OutputRequestTimeRestriction.Set(e.TimeRestriction)
            }).ToList();
        }   
    }
}
