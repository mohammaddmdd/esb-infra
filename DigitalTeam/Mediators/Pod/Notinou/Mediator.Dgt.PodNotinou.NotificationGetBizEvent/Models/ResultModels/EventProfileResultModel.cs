using Mediator.Dgt.PodNotinou.NotificationGetBizEvent.Extentions;
using Mediator.Dgt.PodNotinou.NotificationGetBizEvent.Models.ResponseModels;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.PodNotinou.NotificationGetBizEvent.Models.ResultModels
{
    public class EventProfileResult
    {
        public bool? BusinessActivation { get; set; }

        public List<EventProfileConditionResult> Conditions { get; set; }

        public string Email { get; set; }

        public List<string> Mobile { get; set; }

        public string PrimaryId { get; set; }

        public string PrimaryIdType { get; set; }

        public string SecondaryId { get; set; }

        public string SecondaryIdType { get; set; }

        public string InsertTime { get; set; }

        public long? SsoId { get; set; }

        public static EventProfileResult Create(EventProfileResponse response, ILogger logger)
        {
            if (response == null) return null;

            return new EventProfileResult()
            {
                BusinessActivation = response.BusinessActivation,
                Conditions = response.Conditions != null && response.Conditions.Any() ? response.Conditions.Select(item => EventProfileConditionResult.Create(item, logger)).ToList() : null,
                Email = response.Email,
                Mobile = response.Mobile,
                PrimaryId = response.PrimaryId,
                PrimaryIdType = response.PrimaryIdType,
                SecondaryId = response.SecondaryId,
                SecondaryIdType = response.SecondaryIdType,
                SsoId = response.SsoId,
                InsertTime = response.InsertTime.ToSafeStringDateTimeWithoutDefault(logger)
            };
        }
    }
}
