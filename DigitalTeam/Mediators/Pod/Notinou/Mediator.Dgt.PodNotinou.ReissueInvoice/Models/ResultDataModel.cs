using Mediator.Dgt.PodNotinou.ReissueInvoice.Models.ResultModels;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.PodNotinou.ReissueInvoice.Models
{
    internal class ResultData
    {
        public string ReferenceNumber { get; set; }

        public long? TotalCount { get; set; }

        public ResultContent Content { get; set; }

        public static ResultData Create(Response response, ILogger logger)
        {
            if (response == null)
                return null;

            return new ResultData()
            {
                ReferenceNumber = response.ReferenceId,
                TotalCount = response.TotalCount,
                Content = ResultContent.Create(response.Content, logger)
            };
        }
    }
}
