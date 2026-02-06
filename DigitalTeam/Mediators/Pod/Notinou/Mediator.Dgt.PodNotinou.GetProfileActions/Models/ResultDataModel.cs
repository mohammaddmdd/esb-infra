using Mediator.Dgt.PodNotinou.GetProfileActions.Models.ResultModels;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.GetProfileActions.Models
{
    public class ResultData
    {
        public long? TotalCount { get; set; }

        public decimal? Price { get; set; }

        public long? Status { get; set; }

        public string TrackerId { get; set; }

        public List<ResultActionProfile> Content { get; set; }

        public static ResultData Create(Response response, ILogger logger)
        {
            if (response == null) return null;

            return new ResultData()
            {
                Content = ResultActionProfile.Create(response.Content, logger),
                TotalCount = response.TotalCount,
                TrackerId = response.TrackerId,
                Status = response.Status,
                Price = response.Price,
            };
        }
    }
}
