using Mediator.Dgt.PodNotinou.NotificationGetBizEvent.Extentions;
using Mediator.Dgt.PodNotinou.NotificationGetBizEvent.Models.ResponseModels;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.PodNotinou.NotificationGetBizEvent.Models.ResultModels
{
    public class EventResult
    {
        public long? EventId { get; set; }

        public string EventName { get; set; }

        public List<EventProfileResult> Profiles { get; set; }

        public string InsertTimestamp { get; set; }

        public string UpdateTimestamp { get; set; }

        public long? ProfileCount { get; set; }

        public string Description { get; set; }

        public static EventResult Create(EventResponse response, ILogger logger)
        {
            if (response == null) return null;

            return new EventResult()
            {
                EventId = response.EventId,
                EventName = response.EventName,
                Profiles = response.Profiles != null && response.Profiles.Any() ? response.Profiles.Select(item => EventProfileResult.Create(item, logger)).ToList() : null,
                InsertTimestamp = response.InsertTimestamp.ToSafeStringDateTimeWithoutDefault(logger),
                UpdateTimestamp = response.UpdateTimestamp.ToSafeStringDateTimeWithoutDefault(logger),
                ProfileCount = response.ProfileCount,
                Description = response.Description,
            };
        }
    }
}
