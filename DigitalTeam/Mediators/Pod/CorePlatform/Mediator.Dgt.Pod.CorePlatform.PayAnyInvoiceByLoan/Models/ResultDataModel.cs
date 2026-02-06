using Mediator.Dgt.Pod.CorePlatform.PayAnyInvoiceByLoan.Models.ResultModels;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.Pod.CorePlatform.PayAnyInvoiceByLoan.Models
{
    internal class ResultData
    {
        public string ReferenceNumber { get; set; }

        public int? Count { get; set; }

        public string Ott { get; set; }

        public ResultPayAnyInvoiceByLoan Result { get; set; }

        public static ResultData Create(Response response, ILogger logger)
        {
            if (response == null)
                return null;

            return new ResultData()
            {
                ReferenceNumber = response.ReferenceNumber,
                Count = response.Count,
                Ott = response.Ott,
                Result = ResultPayAnyInvoiceByLoan.Create(response.Result, logger)
            };
        }
    }
}