using Mediator.Ex.PodIpg.ApplyVoucher.Models.ResultModels;
using Microsoft.Extensions.Logging;

namespace Mediator.Ex.PodIpg.ApplyVoucher.Models
{
    public class ResultData
    {
        public string ReferenceNumber { get; set; }

        public int? Count { get; set; }

        public string Ott { get; set; }

        public ResultInvoice Invoice { get; set; }

        public static ResultData Create(Response response, ILogger logger)
        {
            if (response == null)
                return null;

            return new ResultData()
            {
                Count = response.Count,
                Ott = string.IsNullOrWhiteSpace(response.Ott) ? null : response.Ott,
                ReferenceNumber = string.IsNullOrWhiteSpace(response.ReferenceNumber) ? null : response.ReferenceNumber,
                Invoice = ResultInvoice.Create(response.Invoice, logger)
            };
        }
    }
}
