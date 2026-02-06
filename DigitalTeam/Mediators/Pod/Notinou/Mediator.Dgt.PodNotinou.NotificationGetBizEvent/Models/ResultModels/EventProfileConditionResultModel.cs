using Mediator.Dgt.PodNotinou.NotificationGetBizEvent.Extentions;
using Mediator.Dgt.PodNotinou.NotificationGetBizEvent.Models.ResponseModels;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.PodNotinou.NotificationGetBizEvent.Models.ResultModels
{
    public class EventProfileConditionResult
    {
        public List<object> ActionStatement { get; set; }

        public bool? Active { get; set; }

        public long? ConditionId { get; set; }

        public List<object> ConditionStatement { get; set; }

        public bool? Customized { get; set; }

        public long? Priority { get; set; }

        public TimeRestrictionResult TimeRestriction { get; set; }

        public long? OriginId { get; set; }

        public bool? Original { get; set; }

        public static EventProfileConditionResult Create(EventProfileConditionResonse response, ILogger logger)
        {
            if (response == null) return null;

            return new EventProfileConditionResult()
            {
                ActionStatement = response.ActionStatement != null && response.ActionStatement.Any() ? response.ActionStatement.ToPascalActionStatement(logger) : null,
                Active = response.Active,
                ConditionId = response.ConditionId,
                ConditionStatement = response.ConditionStatement != null && response.ConditionStatement.Any() ? response.ConditionStatement.ToPascalConditionStatement(logger) : null,
                Customized = response.Customized,
                Priority = response.Priority,
                TimeRestriction = TimeRestrictionResult.Create(response.TimeRestriction),
                OriginId = response.OriginId,
                Original = response.Original,
            };
        }
    }
}
