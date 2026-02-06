using Mediator.Ex.PodIpg.ApplyVoucher.Helpers;
using Mediator.Ex.PodIpg.ApplyVoucher.Models.ResponseModels;
using Microsoft.Extensions.Logging;
namespace Mediator.Ex.PodIpg.ApplyVoucher.Models.ResultModels
{
    public class ResultSaleInfo
    {
        public long? Id { get; set; }

        public decimal? DiscountPercent { get; set; }

        public string StartDate { get; set; }

        public string EndDate { get; set; }

        public string Type { get; set; }

        internal static ResultSaleInfo Create(ResponseSaleInfo data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultSaleInfo()
            {
                Id = data.Id,
                DiscountPercent = data.DiscountPercent,
                StartDate = data.StartDate.ToSafeStringDateTimeWithoutDefault(logger),
                EndDate = data.EndDate.ToSafeStringDateTimeWithoutDefault(logger),
                Type = data.Type,

            };
        }
    }
}
