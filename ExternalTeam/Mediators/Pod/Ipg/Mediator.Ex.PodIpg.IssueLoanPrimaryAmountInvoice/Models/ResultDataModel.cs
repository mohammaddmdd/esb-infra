using Mediator.Ex.PodIpg.IssueLoanPrimaryAmountInvoice.Models.ResultModels;

namespace Mediator.Ex.PodIpg.IssueLoanPrimaryAmountInvoice.Models
{
    public class ResultData
    {
        public string ReferenceNumber { get; set; }

        public int Count { get; set; }

        public string Ott { get; set; }

        public ResultInvoiceSrv Invoice { get; set; }

        public static ResultData Set(Response response)
        {
            if (response == null)
                return null;

            return new ResultData
            {
                Invoice = response.Result,
                ReferenceNumber = response.ReferenceNumber,
                Count = response.Count,
                Ott = response.Ott
            };
        }
    }
}
