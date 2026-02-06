using Mediator.Dgt.PodNotinou.CalculateImmediateInvoice.Models.ResponseModels;
using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.CalculateImmediateInvoice.Models.ResultModels
{
    internal class ResultProductPrice
    {
        public long? Count { get; set; }

        public decimal? Discount { get; set; }

        public List<long?> EventIds { get; set; }

        public decimal? Price { get; set; }

        public long? ProductId { get; set; }

        public string ProductName { get; set; }

        public decimal? Sum { get; set; }

        public static ResultProductPrice Create(ResponseProductPrice data)
        {
            if (data == null)
                return null;

            return new ResultProductPrice()
            {
                Count = data.Count,
                Discount = data.Discount,
                EventIds = data.EventIds,
                Price = data.Price,
                ProductId = data.ProductId,
                ProductName = data.ProductName,
                Sum = data.Sum
            };
        }
    }
}