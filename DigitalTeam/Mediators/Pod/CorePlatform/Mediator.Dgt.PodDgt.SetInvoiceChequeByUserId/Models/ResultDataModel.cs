using Mediator.Dgt.PodDgt.SetInvoiceChequeByUserId.Models.ResultModels;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.PodDgt.SetInvoiceChequeByUserId.Models
{
    public class ResultData
    {
        public ResultInvoiceCheque InvoiceCheque { get; set; }

        public int? Count { get; set; }

        public string ReferenceNumber { get; set; }

        public string Ott { get; set; }

        public static ResultData Create(Response response, ILogger logger)
        {
            if (response == null)
                return null;

            return new ResultData()
            {
                ReferenceNumber = response.ReferenceNumber,
                Count = response.Count,
                Ott = response.Ott,
                InvoiceCheque = ResultInvoiceCheque.Create(response.InvoiceCheque, logger)
            };
        }
    }
}