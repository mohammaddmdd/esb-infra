using Mediator.Ex.Pod.GetEventsBasic.Helper;
using Mediator.Ex.Pod.GetEventsBasic.Models.ResponseModels;
using Microsoft.Extensions.Logging;

namespace Mediator.Ex.Pod.GetEventsBasic.Models.ResultModels
{
    public class BasicEventsResult
    {
        public long? Id { get; set; }

        public string EventName { get; set; }

        public bool? BusinessActivation { get; set; }

        public string InsertTimestamp { get; set; }

        public string UpdateTimestamp { get; set; }

        internal static BasicEventsResult Create(BasicEventResponse response, ILogger logger)
        {
            if (response == null)
                return null;

            return new BasicEventsResult
            {
                Id = response.Id,
                EventName = response.EventName,
                BusinessActivation = response.BusinessActivation,
                InsertTimestamp = response.InsertTimestamp.ToSafeStringDateTimeWithoutDefault(logger),
                UpdateTimestamp = response.UpdateTimestamp.ToSafeStringDateTimeWithoutDefault(logger)
            };
        }
    }
}
