using Mediator.Dgt.PodNotinou.GetEventsOfEventCategory.Helpers;
using Mediator.Dgt.PodNotinou.GetEventsOfEventCategory.Models.ResponseModels;
using Mediator.Dgt.PodNotinou.GetEventsOfEventCategory.Shared;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.PodNotinou.GetEventsOfEventCategory.Models.ResultModels
{
    public class ResultCategoryEvent
    {
        public string PrimaryId { get; set; }

        public string PrimaryIdType { get; set; }

        public string SecondaryId { get; set; }

        public string SecondaryIdType { get; set; }

        public string InsertTime { get; set; }

        public string UpdateTime { get; set; }

        public long? Id { get; set; }

        public List<ResultEvent> Events { get; set; }

        public long? TotalEvent { get; set; }

        public static ResultCategoryEvent Create(ResponseContent data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultCategoryEvent()
            {
                PrimaryId = data.PrimaryId,
                PrimaryIdType = data.PrimaryIdType,
                SecondaryId = data.SecondaryId,
                SecondaryIdType = data.SecondaryIdType,
                InsertTime = data.InsertTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                UpdateTime = data.UpdateTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                Events = data.Events?.Select(e => ResultEvent.Create(e, logger)).ToList(),
                TotalEvent = data.TotalEvent
            };
        }
    }
}
