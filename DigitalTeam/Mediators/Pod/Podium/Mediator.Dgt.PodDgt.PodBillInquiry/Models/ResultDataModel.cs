using Mediator.Dgt.PodDgt.PodBillInquiry.Models.ResponseModels;
using Mediator.Dgt.PodDgt.PodBillInquiry.Models.ResultModels;
using System.Collections.Generic;

namespace Mediator.Dgt.PodDgt.PodBillInquiry.Models
{
    public class ResultData
    {
        public string ReferenceNumber { get; set; }

        public int? Count { get; set; }

        public string Ott { get; set; }

        public List<ResultPodInvoiceBill> PodInvoiceBills { get; set; }

        public static ResultData Create(Response response, ResponseInnerResult innerData)
        {
            if (response == null) return null;

            return new ResultData()
            {
                Ott = string.IsNullOrWhiteSpace(response.Ott) ? null : response.Ott,
                ReferenceNumber = string.IsNullOrWhiteSpace(response.ReferenceNumber) ? null : response.ReferenceNumber,
                Count = response.Count,
                PodInvoiceBills = ResultPodInvoiceBill.Set(innerData?.Data)
            };
        }
    }
}
