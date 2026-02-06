using Mediator.Dgt.PodNotinou.GetEventsWithoutDetails.Models.ResultModels;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.PodNotinou.GetEventsWithoutDetails.Models
{
    internal class ResultData
    {
        public List<ResultContent> Content { get; set; }

        public string ReferenceNumber { get; set; }

        public long? TotalCount { get; set; }

        public static ResultData Create(Response response, ILogger logger)
        {
            if (response == null) return null;

            return new ResultData()
            {
                Content = response.Content?.Select(e=>ResultContent.Create(e,logger)).ToList(),
                ReferenceNumber = response.ReferenceId,
                TotalCount = response.TotalCount
            };
        }
    }
}
