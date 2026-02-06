using Mediator.Dgt.PodNotinou.GetProfiles.Models.ResultModels;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.PodNotinou.GetProfiles.Models
{
    internal class ResultData
    {
        public List<ResultUserProfiles> UserProfiles { get; set; }

        public string ReferenceNumber { get; set; }

        public long? TotalCount { get; set; }
        
        public static ResultData Create(Response response, ILogger logger)
        {
            if (response == null)
                return null;

            return new ResultData()
            {
                ReferenceNumber = response.ReferenceId,
                TotalCount = response.TotalCount,
                UserProfiles = response.Content?.Select(x => ResultUserProfiles.Create(x, logger)).ToList()
            };
        }
    }
}