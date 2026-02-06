using System.Collections.Generic;
using Mediator.Ex.PodIpg.GetInvoiceListBrief.Models.ResponseModels;

namespace Mediator.Ex.PodIpg.GetInvoiceListBrief.Models.ResultModels
{
    public class ResultData
    {
        public int Count { get; set; }
        public string Ott { get; set; }
        public string ReferenceNumber { get; set; }
        public List<InvoiceSrv> InvoiceList { get; set; }
        public AggregationsData Aggregations { get; set; }

        public static ResultData Create(Response response)
        {
            if (response == null)
                return null;

            return new ResultData
            {
                Count = response.Count,
                Ott = !string.IsNullOrWhiteSpace(response.Ott) ? response.Ott : null,
                ReferenceNumber = !string.IsNullOrWhiteSpace(response.ReferenceNumber) ? response.ReferenceNumber : null,
                InvoiceList = response.Result,
                Aggregations= AggregationsData.Create(response.Aggregations)
            };
        }
    }
}
