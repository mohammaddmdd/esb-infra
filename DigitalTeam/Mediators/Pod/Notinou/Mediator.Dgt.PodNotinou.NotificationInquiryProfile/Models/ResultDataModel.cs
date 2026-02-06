using Mediator.Dgt.PodNotinou.NotificationInquiryProfile.Models.ResultModels;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.NotificationInquiryProfile.Models
{
    public class ResultData
    {
        public long? TotalCount { get; set; }

        public List<ResultProfile> Profiles { get; set; }

        public static ResultData Create(Response response, ILogger logger)
        {
            if (response == null) return null;
            
            return new ResultData()
            {
                Profiles = ResultProfile.Create(response.Content, logger),
                TotalCount = response.TotalCount
            };
        }
    }
}
