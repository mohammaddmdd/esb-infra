using Mediator.Dgt.Pod.CorePlatform.ManageUnApplyVoucher.Helpers;
using Mediator.Dgt.Pod.CorePlatform.ManageUnApplyVoucher.Models.ResponseModels;
using Mediator.Dgt.Pod.CorePlatform.ManageUnApplyVoucher.Shared;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.Pod.CorePlatform.ManageUnApplyVoucher.Models.ResultModels
{
    public class ResultVoucherUsageSrv
    {
        public string Hash { get; set; }

        public string ConsumDate { get; set; }

        public decimal? UsedAmount { get; set; }

        public ResultUserSrv User { get; set; }

        public decimal? ConsumedAmount { get; set; }

        public bool? Canceled { get; set; }

        public ResultVoucherShorter VoucherShorter { get; set; }

        public static ResultVoucherUsageSrv Create(ResponseVoucherUsageSrv data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultVoucherUsageSrv()
            {
                Hash = data.Hash,
                ConsumDate = data.ConsumDate.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                UsedAmount = data.UsedAmount,
                User = ResultUserSrv.Create(data.User),
                ConsumedAmount = data.ConsumedAmount,
                Canceled = data.Canceled,
                VoucherShorter = ResultVoucherShorter.Create(data.VoucherShorter, logger)
            };
        }
    }
}
