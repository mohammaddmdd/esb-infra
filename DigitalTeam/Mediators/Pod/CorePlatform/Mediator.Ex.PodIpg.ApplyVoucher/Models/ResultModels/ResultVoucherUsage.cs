using Mediator.Ex.PodIpg.ApplyVoucher.Helpers;
using Mediator.Ex.PodIpg.ApplyVoucher.Models.ResponseModels;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;
namespace Mediator.Ex.PodIpg.ApplyVoucher.Models.ResultModels
{
    public class ResultVoucherUsage
    {
        public string Hash { get; set; }

        public string ConsumDate { get; set; }

        public decimal? UsedAmount { get; set; }

        public ResultUser User { get; set; }

        public decimal? ConsumedAmount { get; set; }

        public bool? Canceled { get; set; }

        public ResultVoucherShorter VoucherShorter { get; set; }

        internal static List<ResultVoucherUsage> Create(List<ResponseVoucherUsageSrv> data, ILogger logger)
        {
            if (data == null)
                return null;

            var results = data.Select(s => new ResultVoucherUsage
            {
                Hash = s.Hash,
                ConsumDate = s.ConsumDate.ToSafeStringDateTimeWithoutDefault(logger),
                UsedAmount = s.UsedAmount,
                ConsumedAmount = s.ConsumedAmount,
                Canceled = s.Canceled,
                User = ResultUser.Create(s.User),
                VoucherShorter = ResultVoucherShorter.Create(s.VoucherShorter, logger)
            }).ToList();
            return results;

        }
    }
}
