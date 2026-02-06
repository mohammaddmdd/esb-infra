using Mediator.Dgt.Pod.CorePlatform.ManageUnApplyVoucher.Models.ResultModels;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.Pod.CorePlatform.ManageUnApplyVoucher.Models
{
    internal class ResultData
    {
        public int? Count { get; set; }

        public string ReferenceNumber { get; set; }

        public string Ott { get; set; }

        public ResultManageUnApplyVoucher UnApplyVoucherResult { get; set; }

        public static ResultData Create(Response response, ILogger logger)
        {
            if (response == null)
                return null;

            return new ResultData()
            {
                ReferenceNumber = response.ReferenceNumber,
                Count = response.Count,
                Ott = response.Ott,
                UnApplyVoucherResult = ResultManageUnApplyVoucher.Create(response.Result, logger)
            };
        }
    }
}