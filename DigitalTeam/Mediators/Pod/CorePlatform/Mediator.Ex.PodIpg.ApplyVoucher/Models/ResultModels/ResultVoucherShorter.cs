using Mediator.Ex.PodIpg.ApplyVoucher.Helpers;
using Mediator.Ex.PodIpg.ApplyVoucher.Models.ResponseModels;
using Microsoft.Extensions.Logging;
namespace Mediator.Ex.PodIpg.ApplyVoucher.Models.ResultModels
{
    public class ResultVoucherShorter
    {
        public long? Id { get; set; }

        public bool? Active { get; set; }

        public string Hash { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public decimal? CreditAmount { get; set; }

        public decimal? DiscountPercentage { get; set; }

        public string CreationDate { get; set; }

        public string ExpireDate { get; set; }

        public decimal? UsedAmount { get; set; }

        public long? Type { get; set; }

        public long? PerUserUsageLimitCount { get; set; }

        public bool? Used { get; set; }

        internal static ResultVoucherShorter Create(ResponseVoucherShorterSrv data, ILogger logger)
        {
            if (data == null)
                return null;
            return new ResultVoucherShorter()
            {
                Id = data.Id,
                Name = data.Name,
                Type = data.Type,
                Active = data.Active,
                CreationDate = data.CreationDate.ToSafeStringDateTimeWithoutDefault(logger),
                ExpireDate = data.ExpireDate.ToSafeStringDateTimeWithoutDefault(logger),
                CreditAmount = data.CreditAmount,
                Description = data.Description,
                Hash = data.Hash,
                DiscountPercentage = data.DiscountPercentage,
                UsedAmount = data.UsedAmount,
                PerUserUsageLimitCount = data.PerUserUsageLimitCount,
                Used = data.Used
            };
        }
    }
}
