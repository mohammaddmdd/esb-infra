using Mediator.Dgt.PodNotinou.CalculateImmediateInvoice.Models.ResultModels;

namespace Mediator.Dgt.PodNotinou.CalculateImmediateInvoice.Models
{
    internal class ResultData
    {
        public string ReferenceNumber { get; set; }

        public long? TotalCount { get; set; }

        public ResultContent Content { get; set; }

        public static ResultData Create(Response response)
        {
            if (response == null)
                return null;

            return new ResultData()
            {
                ReferenceNumber = response.ReferenceId,
                TotalCount = response.TotalCount,
                Content = ResultContent.Create(response.Content)
            };
        }
    }
}