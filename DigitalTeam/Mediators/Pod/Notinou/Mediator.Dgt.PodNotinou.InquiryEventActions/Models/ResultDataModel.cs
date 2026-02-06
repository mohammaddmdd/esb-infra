using Mediator.Dgt.PodNotinou.InquiryEventActions.Models.ResultModels;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.PodNotinou.InquiryEventActions.Models
{
    internal class ResultData
    {
        public long? TotalCount { get; set; }

        public string ReferenceNumber { get; set; }

        public long? Status { get; set; }

        public decimal? Price { get; set; }

        public List<ResultAction> Actions { get; set; }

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
                Actions = response.Content?.Select(e => ResultAction.Create(e, logger)).ToList()
            };
        }
    }
}
