using Mediator.In.Core.BlockDepositWithoutAmountPhoenix.Start.Helper;

namespace Mediator.In.Core.BlockDepositWithoutAmountPhoenix.Start.Models
{
    public class ResultDataModel
    {
        public string DepositNumber { get; set; }
        public string TraceNumber { get; set; }
        public string TransactionDate { get; set; }
        public string WithdrawTraceNumber { get; set; }
        public string DepositTraceNumber { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                TransactionDate = CommonHelper.ToPersianDate(responseModel.ResultData?.Result?.CreationDate),
                DepositNumber = null,
                TraceNumber = responseModel.ResultData?.Result?.Id?.ToString(),
                WithdrawTraceNumber = null,
                DepositTraceNumber = null,
            };
        }
    }
}


