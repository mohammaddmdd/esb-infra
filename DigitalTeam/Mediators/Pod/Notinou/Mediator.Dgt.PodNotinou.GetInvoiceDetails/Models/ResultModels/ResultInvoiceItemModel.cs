using Mediator.Dgt.PodNotinou.GetInvoiceDetails.Models.ResponseModels;

namespace Mediator.Dgt.PodNotinou.GetInvoiceDetails.Models.ResultModels
{
    public class ResultInvoiceItem
    {
        public long? Count { get; set; }

        public decimal? Discount { get; set; }

        public decimal? Price { get; set; }

        public string Description { get; set; }

        public static ResultInvoiceItem Create(ResponseInvoiceItem data)
        {
            if (data == null)
                return null;

            return new ResultInvoiceItem()
            {
                Count = data.Count,
                Discount = data.Discount,
                Price = data.Price,
                Description = data.Description
            };
        }
    }
}
