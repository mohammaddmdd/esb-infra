using Mediator.Dgt.PodNotinou.GetInvoices.Models.ResultModels;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.PodNotinou.GetInvoices.Models
{
    internal class ResultData
    {
        public string ReferenceNumber { get; set; }

        public long? TotalCount { get; set; }

        public List<ResultContent> Content { get; set; }

        public static ResultData Create(Response response , ILogger logger)
        {
            if (response == null)
                return null;

            return new ResultData()
            {
                ReferenceNumber = response.ReferenceId,
                TotalCount = response.TotalCount,
                Content = response.Content?.Select(e => ResultContent.Create(e, logger)).ToList()
            };
        }
    }
}
