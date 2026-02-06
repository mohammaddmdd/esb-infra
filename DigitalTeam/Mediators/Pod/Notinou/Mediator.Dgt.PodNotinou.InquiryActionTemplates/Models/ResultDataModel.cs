using Mediator.Dgt.PodNotinou.InquiryActionTemplates.Models.ResultModels;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.PodNotinou.InquiryActionTemplates.Models
{
    internal class ResultData
    {
        public long? TotalCount { get; set; }

        public string ReferenceNumber { get; set; }

        public long? Status { get; set; }

        public decimal? Price { get; set; }

        public List<ResultTemplate> Templates { get; set; }

        public static ResultData Create(Response response, ILogger logger)
        {
            if (response == null)
                return null;
            return new ResultData()
            {
                TotalCount = response.TotalCount,
                ReferenceNumber = response.ReferenceId,
                Status = response.Status,
                Price = response.Price,
                Templates = response.Content?.Select(e => ResultTemplate.Create(e, logger)).ToList()
            };
        }
    }
}
