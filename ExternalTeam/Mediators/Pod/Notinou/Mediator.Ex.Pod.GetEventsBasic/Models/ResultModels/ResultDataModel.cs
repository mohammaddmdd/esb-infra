using Mediator.Ex.Pod.GetEventsBasic.Models.ResponseModels;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.Pod.GetEventsBasic.Models.ResultModels
{
    public class ResultData
    {
        public List<BasicEventsResult> Content { get; set; }

        public long? TotalCount { get; set; }

        public long? Status { get; set; }

        public decimal? Price { get; set; }

        public string TrackerId { get; set; }

        internal static ResultData Create(Response response, ILogger logger)
        {
            if (response == null)
                return null;

            return new ResultData()
            {
                Content =  response.Content?.Select(item => BasicEventsResult.Create(item, logger)).ToList(),
                TotalCount = response.TotalCount,
                Status = response.Status,
                Price = response.Price,
                TrackerId = response.TrackerId,
            };
        }
    }
}
