using Mediator.Dgt.PodNotinou.GetActionsOfProfileEvent.Models.ResultModels;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.PodNotinou.GetActionsOfProfileEvent.Models
{
    internal class ResultData
    {
        public List<ResultProfileAction> ProfileActions { get; set; }

        public string ReferenceNumber { get; set; }

        public long? TotalCount { get; set; }

        public static ResultData Create(Response response, ILogger logger)
        {
            if (response == null) return null;

            return new ResultData()
            {
                ProfileActions = response.Content?.Select(e=> ResultProfileAction.Create(e,logger)).ToList(),
                ReferenceNumber = response.ReferenceId,
                TotalCount = response.TotalCount
            };
        }
    }
}
