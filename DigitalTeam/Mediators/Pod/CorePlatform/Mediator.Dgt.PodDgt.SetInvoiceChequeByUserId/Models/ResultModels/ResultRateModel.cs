using Mediator.Dgt.PodDgt.SetInvoiceChequeByUserId.Models.ResponseModels;

namespace Mediator.Dgt.PodDgt.SetInvoiceChequeByUserId.Models.ResultModels
{
    public class ResultRate
    {
        public decimal? Rate { get; set; }

        public long? RateCount { get; set; }

        public static ResultRate Create(ResponseRate data)
        {
            if (data == null)
                return null;

            return new ResultRate()
            {
                Rate = data.Rate,
                RateCount = data.RateCount
            };
        }
    }
}