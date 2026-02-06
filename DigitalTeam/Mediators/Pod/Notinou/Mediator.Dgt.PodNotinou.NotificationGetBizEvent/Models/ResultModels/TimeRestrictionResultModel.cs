using Mediator.Dgt.PodNotinou.NotificationGetBizEvent.Models.ResponseModels;

namespace Mediator.Dgt.PodNotinou.NotificationGetBizEvent.Models.ResultModels
{
    public class TimeRestrictionResult
    {
        public string From { get; set; }

        public string SendTime { get; set; }

        public string To { get; set; }

        public static TimeRestrictionResult Create(TimeRestrictionResponse response)
        {
            if (response == null) return null;

            return new TimeRestrictionResult()
            {
                From = response.From,
                SendTime = response.SendTime,
                To = response.To,
            };
        }
    }
}
