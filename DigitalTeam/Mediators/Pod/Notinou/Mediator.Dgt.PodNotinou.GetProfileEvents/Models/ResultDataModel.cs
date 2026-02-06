using Mediator.Dgt.PodNotinou.GetProfileEvents.Models.ResultModels;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
namespace Mediator.Dgt.PodNotinou.GetProfileEvents.Models
{
    public class ResultData
    {
        public string TotalCount { get; set; }

        public string Status { get; set; }

        public string Price { get; set; }

        public string TrackerId { get; set; }

        public List<ResultContent> Content { get; set; }

        public static ResultData Create(Response response, ILogger logger)
        {
            if (response == null)
                return null;
            return new ResultData()
            {
                TotalCount = response.TotalCount.ToSafeString(),
                Price = response.Price.ToSafeString(),
                TrackerId = response.TrackerId.ToSafeString(),
                Status = response.Status.ToSafeString(),
                Content = ResultContent.Create(response.Content, logger)
            };
        }
    }
}
