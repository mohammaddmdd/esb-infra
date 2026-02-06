using Mediator.Dgt.PodNotinou.CalculateImmediateInvoice.Models.ResponseModels;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.PodNotinou.CalculateImmediateInvoice.Models.ResultModels
{
    internal class ResultContent
    {
        public decimal? Price { get; set; }

        public string FromDate { get; set; }

        public string ToDate { get; set; }

        public string TimeType { get; set; }

        public List<ResultProductPrice> ProductPrices { get; set; }

        public static ResultContent Create(ResponseContent data)
        {
            if (data == null)
                return null;

            return new ResultContent()
            {
                Price = data.Price,
                FromDate = data.FromDate,
                ToDate = data.ToDate,
                TimeType = data.TimeType,
                ProductPrices = data.ProductPrices?.Select(ResultProductPrice.Create).ToList()
            };
        }
    }
}