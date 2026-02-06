using Mediator.Dgt.PodNotinou.GetEventsWithoutDetailsByUser.Models.ResultModels;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.PodNotinou.GetEventsWithoutDetailsByUser.Models
{
    internal class ResultData
    {
        public List<ResultProfileEvent> ProfileEvents { get; set; }

        public string ReferenceNumber { get; set; }

        public long? TotalCount { get; set; }

        public static ResultData Create(Response response, ILogger logger)
        {
            if (response == null) return null;

            return new ResultData()
            {
                ProfileEvents = response.Content?.Select(e => ResultProfileEvent.Create(e, logger)).ToList(),
                ReferenceNumber = response.ReferenceId,
                TotalCount = response.TotalCount
            };
        }
    }
}