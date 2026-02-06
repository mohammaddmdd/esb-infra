using Mediator.Dgt.PodNotinou.GetProfileContacts.Models.ResultModels;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.PodNotinou.GetProfileContacts.Models
{
    internal class ResultData
    {
        public string ReferenceNumber { get; set; }

        public long? TotalCount { get; set; }

        public List<ResultProfileInfo> ProfileInfo { get; set; }

        internal static ResultData Create(Response response, ILogger logger)
        {
            if (response == null)
                return null;

            return new ResultData()
            {
                ReferenceNumber = response.ReferenceId,
                TotalCount = response.TotalCount,
                ProfileInfo = response.Content?.Select(x => ResultProfileInfo.Create(x, logger)).ToList()
            };
        }

    }
}
