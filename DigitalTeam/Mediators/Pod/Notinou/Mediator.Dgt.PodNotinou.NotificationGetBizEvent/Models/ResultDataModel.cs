using Mediator.Dgt.PodNotinou.NotificationGetBizEvent.Models.ResultModels;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.PodNotinou.NotificationGetBizEvent.Models
{
    public class ResultData
    {
        public EventResult Content { get; set; }

        public long? TotalCount { get; set; }

        public long? Status { get; set; }

        public decimal? Price { get; set; }

        public string TrackerId { get; set; }

        public static ResultData Create(Response response, ILogger logger)
        {
            if (response == null) return null;

            return new ResultData()
            {
                Content = EventResult.Create(response.Content, logger),
                TotalCount = response.TotalCount,
                Status = response.Status,
                Price = response.Price,
                TrackerId = response.TrackerId
            };
        }
    }
}
