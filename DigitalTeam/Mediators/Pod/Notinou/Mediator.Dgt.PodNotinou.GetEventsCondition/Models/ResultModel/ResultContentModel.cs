using Mediator.Dgt.PodNotinou.GetEventsCondition.Helpers;
using Mediator.Dgt.PodNotinou.GetEventsCondition.Models.ResponseModels;
using Mediator.Dgt.PodNotinou.GetEventsCondition.Shared;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.PodNotinou.GetEventsCondition.Models.ResultModel
{
    public class ResultContent
    {
        public string InsertTime { get; set; }

        public string UpdateTime { get; set; }

        public string EventName { get; set; }

        public long? EventId { get; set; }

        public List<ResultProfile> Profiles { get; set; }

        public long? ProfileCount { get; set; }

        public string Description { get; set; }

        public static ResultContent Create(ResponseContent data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultContent()
            {
                InsertTime = data.InsertTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                UpdateTime = data.UpdateTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                EventName = data.EventName,
                EventId = data.EventId,
                Profiles = data.Profiles?.Select(e => ResultProfile.Create(e, logger)).ToList(),
                ProfileCount = data.ProfileCount,
                Description = data.Description
            };
        }
    }
}
