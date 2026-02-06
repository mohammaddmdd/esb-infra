using Mediator.Dgt.PodNotinou.IssueImmediateInvoice.Models.ResultModels;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.PodNotinou.IssueImmediateInvoice.Models
{
    public class ResultData
    {
        public long? TotalCount { get; set; }

        public string ReferenceNumber { get; set; }

        public ResultContent Content { get; set; }

        public static ResultData Create(Response response, ILogger logger)
        {
            if (response == null)
                return null;
            return new ResultData()
            {
                TotalCount = response.TotalCount,
                ReferenceNumber = response.ReferenceId,
                Content = ResultContent.Create(response.Content, logger)
            };
        }
    }
}