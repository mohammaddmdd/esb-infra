using Mediator.Dgt.PodNotinou.GetEventsCondition.Helpers;
using Mediator.Dgt.PodNotinou.GetEventsCondition.Models.ResponseModels;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.GetEventsCondition.Models.ResultModel
{
    public class ResultCondition
    {
        public long? ConditionId { get; set; }

        public long? OriginId { get; set; }

        public List<object> ConditionStatement { get; set; }

        public List<object> ActionStatement { get; set; }

        public ResultTimeRestriction TimeRestriction { get; set; }

        public long? Priority { get; set; }

        public bool? Active { get; set; }

        public bool? Customized { get; set; }

        public string ConditionType { get; set; }

        public static ResultCondition Create(ResponseCondition data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultCondition()
            {
                ConditionId = data.ConditionId,
                OriginId = data.OriginId,
                ConditionStatement = CommonHelper.ConvertCamelConditionStatementToPascal(data.ConditionStatement, logger),
                ActionStatement = CommonHelper.ConvertCamelActionStatementToPascal(data.ActionStatement, logger),
                TimeRestriction = ResultTimeRestriction.Create(data.TimeRestriction),
                Priority = data.Priority,
                Active = data.Active,
                Customized = data.Customized,
                ConditionType = data.ConditionType
            };
        }
    }
}
