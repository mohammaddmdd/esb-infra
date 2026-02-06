using Mediator.Dgt.PodNotinou.GetEventsOfEventCategory.Models.ResultModels;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.PodNotinou.GetEventsOfEventCategory.Models
{
    public class ResultData
    {
        public long? TotalCount { get; set; }

        public string ReferenceNumber { get; set; }

        public List<ResultCategoryEvent> CategoryEvents { get; set; }

        public static ResultData Create(Response response, ILogger logger)
        {
            if (response == null)
                return null;

            return new ResultData()
            {
                TotalCount = response.TotalCount,
                ReferenceNumber = response.ReferenceId.ToSafeString(),
                CategoryEvents = response.Content?.Select(e => ResultCategoryEvent.Create(e, logger)).ToList(),
            };
        }
    }
}

