using Mediator.Ex.PodIpg.GetInvoiceListBrief.Models.ResponseModels;

namespace Mediator.Ex.PodIpg.GetInvoiceListBrief.Models.ResultModels
{
    public class AggregationsData
    {
        public decimal? PayableAmountSum { get; set; }
        public decimal? DelegationAmountSum { get; set; }
        public decimal? TotalAmountSum { get; set; }

        internal static AggregationsData Create(Aggregations aggregations)
        {
            if (aggregations == null) return null;

            return new AggregationsData
            {
                DelegationAmountSum = aggregations.DelegationAmountSum,
                PayableAmountSum = aggregations.PayableAmountSum,
                TotalAmountSum = aggregations.TotalAmountSum
            };
        }
    }
}
