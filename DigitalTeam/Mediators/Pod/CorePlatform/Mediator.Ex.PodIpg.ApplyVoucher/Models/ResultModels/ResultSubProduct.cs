using Mediator.Ex.PodIpg.ApplyVoucher.Models.ResponseModels;
using System.Collections.Generic;
using System.Linq;
namespace Mediator.Ex.PodIpg.ApplyVoucher.Models.ResultModels
{
    public class ResultSubProduct
    {
        public long? Id { get; set; }

        public ResultImageInfo PreviewInfo { get; set; }

        public decimal? AvailableCount { get; set; }

        public decimal? Price { get; set; }

        public decimal? Discount { get; set; }

        public List<ResultAttributeValue> AttributeValues { get; set; }

        internal static List<ResultSubProduct> Create(List<ResponseSubProductSrv> data)
        {
            if (data == null)
                return null;

            var results = data.Select(s => new ResultSubProduct
            {
                Id = s.Id,
                PreviewInfo = ResultImageInfo.Create(s.PreviewInfo),
                AvailableCount = s.AvailableCount,
                Price = s.Price,
                Discount = s.Discount,
                AttributeValues = ResultAttributeValue.Create(s.AttributeValues)
            }).ToList();
            return results;
        }
    }
}
